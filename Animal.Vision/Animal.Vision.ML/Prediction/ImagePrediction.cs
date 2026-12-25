namespace Animal.Vision.ML.Prediction;

/// <summary>
/// ML.NET 이미지 분류 모델이 반환하는 내부 전용 원본 출력(DTO) Class입니다.
/// </summary>
internal class ImagePrediction
{
    /// <summary>
    /// 모델이 예측한 동물 Class별 신뢰도 점수 배열입니다.
    /// </summary>
    /// <value>0.0f~1.0f 사이의 Softmax 확률 배열이며 총합은 약 1.0f입니다.</value>
    /// <remarks>ML.NET 출력 열 이름과 일치해야 하므로 Property 이름은 반드시 Score여야 합니다.</remarks>
    public float[] Score { get; set; } = Array.Empty<float>();
}
