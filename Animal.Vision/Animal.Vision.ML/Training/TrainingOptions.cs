namespace Animal.Vision.ML.Training;

/// <summary>
/// 모델 학습에 사용하는 하이퍼파라미터(Hyperparameter) 설정입니다.
/// </summary>
/// <remarks>
/// 값을 따로 지정하지 않으면 검증된 기본값이 자동으로 적용됩니다.
/// </remarks>
public record TrainingOptions
{
    /// <summary>
    /// 데이터 섞기(Shuffle)와 분할(Split) 결과를 재현하기 위한 난수 Seed입니다.
    /// </summary>
    /// <remarks>어떤 고정 정수든 동작하며, 42는 머신러닝 분야에서 관례적으로 널리 쓰는 기본값입니다.</remarks>
    public int Seed { get; init; } = 42;

    /// <summary>
    /// 전체 데이터 중 학습에 쓰지 않고 성능 평가(Evaluate)용으로 분리할 비율입니다.
    /// </summary>
    /// <value>0.2는 전체의 20%를 평가용(TestSet), 나머지 80%를 학습용(TrainSet)으로 사용합니다.</value>
    public double TestFraction { get; init; } = 0.2;

    /// <summary>
    /// 학습 데이터 전체를 처음부터 끝까지 몇 번 반복해 학습할지(Epoch) 정합니다.
    /// </summary>
    /// <remarks>ML.NET 기본값은 조기 종료(Early Stopping) 포함 200회이며, 이 프로젝트는 조기 종료를 끄고 소규모 데이터셋을 빠르게 학습하기 위해 30회를 기본값으로 사용합니다. 적정 횟수는 데이터셋에 따라 평가 정확도를 보며 조정합니다.</remarks>
    public int Epoch { get; init; } = 30;

    /// <summary>
    /// 한 단계마다 모델의 가중치(Weight)를 얼마나 크게 조정할지 정하는 학습률(Learning Rate)입니다.
    /// </summary>
    /// <remarks>0.01f는 ML.NET ImageClassificationTrainer의 공식 기본값입니다. 적정 값은 데이터셋과 배치 크기에 따라 실험으로 조정합니다.</remarks>
    public float LearningRate { get; init; } = 0.01f;

    /// <summary>
    /// 한 번의 Epoch에서 학습 데이터를 약 몇 묶음(Batch)으로 나눌지 정하는 기준값입니다.
    /// </summary>
    /// <remarks>사진 수에 맞춰 BatchSize를 자동 계산할 때 사용하며, 1~16장 사이로 제한합니다.</remarks>
    public int TargetBatches { get; init; } = 5;

    /// <summary>
    /// 한 묶음(BatchSize)에 들어갈 최소 사진 장수입니다.
    /// </summary>
    /// <remarks>사진 수가 적을 때 나눗셈 결과가 0이 되어 학습이 실패하는 것을 막습니다.</remarks>
    public int MinBatchSize { get; init; } = 1;

    /// <summary>
    /// 한 묶음(BatchSize)에 들어갈 최대 사진 장수입니다.
    /// </summary>
    /// <remarks>사진이 많아져도 CPU 학습 시 메모리 사용량이 과도하게 커지지 않도록 제한합니다.</remarks>
    public int MaxBatchSize { get; init; } = 16;
}
