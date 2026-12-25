namespace Animal.Vision.ML;

/// <summary>
/// 학습과 판별에서 공통으로 사용하는 ML 열 이름과 모델 파일 경로 규칙입니다.
/// </summary>
public static class ModelConfig
{
    /// <summary>문자열 Label을 학습용 숫자 키로 변환할 때 사용하는 ML.NET 열 이름입니다.</summary>
    internal const string LabelKey = "LabelKey";

    /// <summary>ML.NET 분류기가 예측 키와 Label 목록(KeyValues)을 저장하는 기본 출력 열 이름입니다.</summary>
    internal const string PredictedLabel = "PredictedLabel";

    /// <summary>
    /// 기준 폴더 아래의 모델 파일(MLModels\model.zip) 전체 경로를 만듭니다.
    /// </summary>
    public static string GetModelPath(string baseFolder) =>
        Path.Combine(baseFolder, "MLModels", "model.zip");
}
