namespace Animal.Vision.ML.Models;

/// <summary>
/// 사진 한 장의 최종 판별 결과를 담는 불변 결과(Record)입니다.
/// </summary>
public record PredictionResult(
    AnimalScore[] Scores,
    AnimalScore Best,
    double InferenceMilliseconds);
