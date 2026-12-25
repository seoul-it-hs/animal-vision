using Microsoft.ML.Data;

namespace Animal.Vision.ML.Models;

/// <summary>
/// ML.NET 학습 및 추론에 입력하는 사진 한 장과 정답 데이터입니다.
/// </summary>
public class ImageData
{
    /// <summary>
    /// 사진 파일의 원본 Byte 배열입니다. 사진마다 길이가 달라 가변 Vector로 선언합니다.
    /// </summary>
    [VectorType]
    public byte[] Image { get; set; } = Array.Empty<byte>();

    /// <summary>
    /// 학습할 때는 "Cat", "Dog" 같은 정답을, 새 사진을 판별할 때는 빈 문자열을 넣습니다.
    /// </summary>
    public string Label { get; set; } = "";
}
