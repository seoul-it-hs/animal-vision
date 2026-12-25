using Animal.Vision.ML.Models;

namespace Animal.Vision.ML.Prediction;

/// <summary>
/// 외부 앱(웹 등)에서 동물 사진 판별 기능을 사용하기 위한 서비스 Interface입니다.
/// </summary>
public interface IVisionPredictionService
{
    /// <summary>학습된 모델 엔진이 준비되어 있는지 여부입니다.</summary>
    bool HasPredictionEngine { get; }

    /// <summary>사진 Byte 배열을 받아 동물별 신뢰도와 최고점 결과를 반환합니다.</summary>
    PredictionResult Predict(byte[] imageBytes);
}
