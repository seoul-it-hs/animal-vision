namespace Animal.Vision.ML.Models;

/// <summary>
/// 한 동물의 종류와 예측 점수를 함께 담는 불변 결과(Record)입니다.
/// </summary>
public record AnimalScore(AnimalType Type, float Score, string ModelLabel)
{
    /// <summary>0~1 사이의 원점수를 화면 표시용 백분율(0~100)로 변환해 반환합니다.</summary>
    public double Percentage => Score * 100.0;
}
