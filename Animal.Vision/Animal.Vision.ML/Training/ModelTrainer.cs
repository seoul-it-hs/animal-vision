using Animal.Vision.ML.Models;
using Animal.Vision.ML.Prediction;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms;
using Microsoft.ML.Vision;
using System.Diagnostics;

namespace Animal.Vision.ML.Training;

/// <summary>
/// MobileNetV2 전이학습(Transfer Learning)으로 이미지 분류 모델을 학습·평가하고 저장된 모델을 검증합니다.
/// </summary>
public static class ModelTrainer
{
    /// <summary>
    /// 사진 목록을 학습용과 평가용으로 분할해 모델을 학습·평가하고 지정한 경로에 model.zip으로 저장합니다.
    /// </summary>
    public static void Train(
        List<ImageData> photos, string workspace, string modelFile, TrainingOptions trainingOptions = null)
    {
        trainingOptions ??= new TrainingOptions();

        MLContext ml = new MLContext(seed: trainingOptions.Seed);
        IDataView photoTable = ml.Data.LoadFromEnumerable(photos);
        IDataView shuffled = ml.Data.ShuffleRows(photoTable, seed: trainingOptions.Seed);
        // 평가 비율(TestFraction)만큼 평가용으로 떼어 두고 나머지로 학습한다.
        var split = ml.Data.TrainTestSplit(shuffled, testFraction: trainingOptions.TestFraction, seed: trainingOptions.Seed);
        int trainingImageCount = split.TrainSet.GetColumn<string>(nameof(ImageData.Label)).Count();
        int testImageCount = photos.Count - trainingImageCount;

        // 동물 이름을 알파벳 순(ByValue) 숫자로 바꾼 뒤 학습한다. 이 순서가 모델의 Score 배열 순서가 된다. (인수 순서: 출력 열, 입력 열)
        var labelToKey = ml.Transforms.Conversion.MapValueToKey(
            ModelConfig.LabelKey, nameof(ImageData.Label),
            keyOrdinality: ValueToKeyMappingEstimator.KeyOrdinality.ByValue);
        var trainerOptions = CreateOptions(trainingImageCount, workspace, trainingOptions);

        // 재현성을 위해 학습 시작 전 하이퍼파라미터와 데이터 분할 설정을 기록한다.
        Console.WriteLine(
            $"설정: Arch={trainerOptions.Arch}, Seed={trainingOptions.Seed}, " +
            $"Train={trainingImageCount}장, Test={testImageCount}장, " +
            $"Epoch={trainingOptions.Epoch}, BatchSize={trainerOptions.BatchSize}, " +
            $"LearningRate={trainingOptions.LearningRate}");
        Console.WriteLine("학습을 시작합니다...");

        var trainer = ml.MulticlassClassification.Trainers.ImageClassification(trainerOptions);
        var pipeline = labelToKey.Append(trainer);

        // 사진 읽기와 평가 시간을 제외하고 학습 시간만 잰다.
        Stopwatch timer = Stopwatch.StartNew();
        ITransformer model = pipeline.Fit(split.TrainSet);
        timer.Stop();
        Console.WriteLine($"학습 시간:     {timer.Elapsed.TotalSeconds:F2}초");

        // 평가 사진의 예측을 만든 뒤 정답과 비교한다.
        IDataView predictions = model.Transform(split.TestSet);
        PrintResults(ml, predictions);

        ml.Model.Save(model, photoTable.Schema, modelFile);
        double modelSizeMB = new FileInfo(modelFile).Length / (double)ImageValidator.BytesPerMB;
        List<string> savedClasses = PredictionConverter.ReadLabelNames(predictions.Schema);
        Console.WriteLine($"모델 저장 완료: {modelFile} ({modelSizeMB:F1} MB)");
        Console.WriteLine($"저장된 클래스: {string.Join(", ", savedClasses)}");
    }

    /// <summary>
    /// 저장된 모델 파일을 다시 열어 테스트 폴더의 사진들을 판별하고 결과를 출력합니다.
    /// </summary>
    public static void TestSavedModel(
        string modelFile, string testFolder, TrainingOptions trainingOptions = null)
    {
        trainingOptions ??= new TrainingOptions();

        string[] files = Directory.GetFiles(testFolder);
        Array.Sort(files);
        Console.WriteLine($"테스트 폴더: {testFolder} ({files.Length}장)");
        if (files.Length == 0)
        {
            Console.WriteLine("테스트할 사진이 없습니다.");
            return;
        }

        MLContext ml = new MLContext(seed: trainingOptions.Seed);
        ITransformer model = ml.Model.Load(modelFile, out _);
        using var engine = ml.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);

        foreach (string file in files)
        {
            ImageData photo = DatasetReader.ReadPhoto(file, AnimalType.Unknown);
            if (photo == null)
            {
                continue;
            }

            // 웹과 같은 구간만 재고 이름과 점수를 같은 방식으로 묶는다.
            Stopwatch timer = Stopwatch.StartNew();
            ImagePrediction output = engine.Predict(photo);
            timer.Stop();

            PredictionResult result = PredictionConverter.CreateResult(
                output, engine.OutputSchema, timer.Elapsed.TotalMilliseconds);
            string name = Path.GetFileName(file);
            Console.WriteLine($"- {name} -> {result.Best.ModelLabel} {result.Best.Score:P2} ({result.InferenceMilliseconds:F1} ms)");
        }
    }

    /// <summary>
    /// TrainingOptions 설정과 학습 사진 수를 바탕으로 ML.NET 이미지 분류기 옵션을 생성합니다.
    /// </summary>
    private static ImageClassificationTrainer.Options CreateOptions(
        int trainingImageCount, string workspace, TrainingOptions trainingOptions)
    {
        int batchSize = Math.Clamp(
            trainingImageCount / trainingOptions.TargetBatches,
            trainingOptions.MinBatchSize,
            trainingOptions.MaxBatchSize);

        // CPU 환경에서도 빠르게 학습할 수 있는 경량 모델(MobilenetV2)을 사용한다.
        // 조기 종료·학습률 자동 조정·내부 검증 분할을 꺼서 정한 횟수만큼 반복한다.
        return new ImageClassificationTrainer.Options
        {
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            FeatureColumnName = nameof(ImageData.Image),
            LabelColumnName = ModelConfig.LabelKey,
            WorkspacePath = workspace,
            BatchSize = batchSize,
            Epoch = trainingOptions.Epoch,
            LearningRate = trainingOptions.LearningRate,
            LearningRateScheduler = null,
            EarlyStoppingCriteria = null,
            ValidationSetFraction = null
        };
    }

    /// <summary>
    /// 전체 정답률, 클래스별 정답률 평균, LogLoss, 혼동 행렬(Confusion Matrix)을 콘솔에 출력합니다.
    /// </summary>
    private static void PrintResults(MLContext ml, IDataView results)
    {
        var metrics = ml.MulticlassClassification.Evaluate(results, labelColumnName: ModelConfig.LabelKey);
        Console.WriteLine($"MicroAccuracy: {metrics.MicroAccuracy:P2}");
        Console.WriteLine($"MacroAccuracy: {metrics.MacroAccuracy:P2}");
        Console.WriteLine($"LogLoss:       {metrics.LogLoss:F4} (0에 가까울수록 좋음)");
        Console.WriteLine("혼동 행렬 (행 = 실제 동물, 열 = 예측 동물)");
        Console.WriteLine(metrics.ConfusionMatrix.GetFormattedConfusionTable());
    }
}
