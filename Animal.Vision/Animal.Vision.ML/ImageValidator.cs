using StbImageSharp;

namespace Animal.Vision.ML;

/// <summary>
/// 업로드 및 학습용 이미지 파일의 크기, 확장자, 실제 Decoding 가능 여부를 검사합니다.
/// </summary>
public static class ImageValidator
{
    /// <summary>허용하는 최대 사진 파일 크기(MB)입니다.</summary>
    /// <remarks>고화질 스마트폰 사진은 허용하면서도 업로드·Base64 변환 시 서버 메모리 과부하를 막기 위한 상한입니다.</remarks>
    public const int MaxFileSizeMB = 20;

    /// <summary>허용하는 최대 사진 파일 크기(Byte)입니다.</summary>
    public const int MaxFileBytes = MaxFileSizeMB * BytesPerMB;

    /// <summary>파일 선택 창(accept)과 검사에서 공통으로 허용하는 확장자 목록입니다.</summary>
    public const string AllowedExtensions = $"{Jpg},{Jpeg},{Png}";

    // 1MB = 1024KB, 1KB = 1024Byte이므로 MB를 Byte 단위로 변환할 때 사용한다.
    internal const int BytesPerMB = 1024 * 1024;
    private const string Jpg = ".jpg";
    private const string Jpeg = ".jpeg";
    private const string Png = ".png";

    /// <summary>
    /// 파일 확장자에 맞는 웹 미리보기용 MIME 형식을 반환합니다. 지원하지 않으면 빈 문자열을 돌려줍니다.
    /// </summary>
    public static string GetMimeType(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            Jpg or Jpeg => "image/jpeg",
            Png => "image/png",
            _ => ""
        };
    }

    /// <summary>
    /// 허용된 확장자이며 실제로 Decoding 가능한 정상 이미지인지 확인합니다.
    /// </summary>
    public static bool IsValid(string fileName, byte[] imageBytes)
    {
        if (imageBytes.Length == 0)
        {
            return false;
        }
        if (GetMimeType(fileName) == "")
        {
            return false;
        }

        try
        {
            // 사진을 실제로 Decoding해 손상 여부를 확인한다. 모델에는 원본 Byte를 전달한다.
            ImageResult.FromMemory(imageBytes);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
