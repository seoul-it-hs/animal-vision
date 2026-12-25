using Animal.Vision.ML.Models;
using Animal.Vision.ML.Training;

namespace Animal.Vision.Trainer;

/// <summary>
/// 콘솔에서 데이터셋 학습과 저장된 모델 검증을 실행하는 진입점입니다.
/// </summary>
class Program
{
    /// <summary>
    /// 경로 준비 → 사진 읽기 → 모델 학습 → 저장 모델 확인 순서로 실행합니다.
    /// </summary>
    static int Main()
    {
        try
        {
            Console.WriteLine("=== [1/4] 경로 준비 ===");
            TrainingPaths paths = new TrainingPaths();
            paths.Prepare();

            Console.WriteLine();
            Console.WriteLine("=== [2/4] 데이터 로드 ===");
            TrainingOptions options = new TrainingOptions();
            List<ImageData> photos = DatasetReader.Load(paths.Dataset);

            Console.WriteLine();
            Console.WriteLine("=== [3/4] 모델 학습 및 평가 ===");
            ModelTrainer.Train(photos, paths.TrainingCacheFolder, paths.ModelFilePath, options);

            Console.WriteLine();
            Console.WriteLine("=== [4/4] 저장된 모델 검증 ===");
            ModelTrainer.TestSavedModel(paths.ModelFilePath, paths.TestImages, options);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"학습 또는 판별 실패 · {error.Message}");
            return 1;
        }
    }
}
