using Animal.Vision.ML.Models;

namespace Animal.Vision.ML.Training;

/// <summary>
/// Dataset 폴더에서 AnimalType별 학습 이미지를 읽고 유효성을 검사합니다.
/// </summary>
public static class DatasetReader
{
    /// <summary>
    /// AnimalType에 등록된 동물 폴더만 순회해 유효한 사진 목록을 읽어옵니다.
    /// </summary>
    public static List<ImageData> Load(string dataset)
    {
        List<ImageData> photos = new List<ImageData>();
        // 사진이 한 장 이상 있는 동물 종류만 센다.
        int classCount = 0;

        foreach (AnimalType label in Enum.GetValues<AnimalType>())
        {
            // Unknown은 판별할 때만 쓰므로 학습에 넣지 않는다.
            if (label == AnimalType.Unknown)
            {
                continue;
            }

            string folder = Path.Combine(dataset, label.ToString());
            if (!Directory.Exists(folder))
            {
                continue;
            }

            string[] files = Directory.GetFiles(folder);
            Array.Sort(files);
            int validPhotoCount = 0;

            foreach (string file in files)
            {
                ImageData photo = ReadPhoto(file, label);
                if (photo == null)
                {
                    continue;
                }
                photos.Add(photo);
                validPhotoCount++;
            }

            if (validPhotoCount > 0)
            {
                classCount++;
            }
            Console.WriteLine($"- {label}: {validPhotoCount}장");
        }

        if (classCount < 2)
        {
            throw new Exception("AnimalType에 등록된 동물 중 두 종류 이상에 사진이 필요합니다.");
        }
        Console.WriteLine($"총 {photos.Count}장 ({classCount}개 클래스)");
        return photos;
    }

    /// <summary>
    /// 사진 파일 한 장을 읽어 ImageData로 반환합니다. 읽을 수 없거나 유효하지 않으면 null을 돌려줍니다.
    /// </summary>
    public static ImageData ReadPhoto(string path, AnimalType label)
    {
        try
        {
            // 큰 파일은 배열을 만들기 전에 건너뛰어 메모리를 아낀다.
            FileInfo file = new FileInfo(path);
            if (file.Length > ImageValidator.MaxFileBytes)
            {
                Console.WriteLine($"용량 초과로 제외한 사진 {path}");
                return null;
            }

            byte[] bytes = File.ReadAllBytes(path);
            if (!ImageValidator.IsValid(path, bytes))
            {
                Console.WriteLine($"형식 오류로 제외한 사진 {path}");
                return null;
            }

            return new ImageData
            {
                Image = bytes,
                Label = label == AnimalType.Unknown ? "" : label.ToString()
            };
        }
        catch (Exception error)
        {
            Console.WriteLine($"사진 읽기 실패 {path} {error.Message}");
        }
        return null;
    }
}
