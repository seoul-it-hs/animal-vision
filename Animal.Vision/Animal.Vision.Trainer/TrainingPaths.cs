using Animal.Vision.ML;
using Animal.Vision.ML.Models;

namespace Animal.Vision.Trainer;

/// <summary>
/// 솔루션 위치를 기준으로 데이터셋, 테스트 이미지, 학습 캐시, 모델 저장 경로를 준비합니다.
/// </summary>
public class TrainingPaths
{
    /// <summary>학습용 사진이 동물별 폴더로 들어 있는 Dataset 경로입니다.</summary>
    public string Dataset { get; private set; }

    /// <summary>저장된 모델을 검증할 새 사진들이 들어 있는 TestImages 경로입니다.</summary>
    public string TestImages { get; private set; }

    /// <summary>학습 완료 후 model.zip을 저장할 웹 프로젝트 내부 경로입니다.</summary>
    public string ModelFilePath { get; private set; }

    /// <summary>TensorFlow가 학습 중 사용하는 영문 임시 캐시 폴더 경로입니다.</summary>
    public string TrainingCacheFolder { get; private set; }

    /// <summary>
    /// 프로젝트 루트 폴더를 기준으로 사진 폴더와 모델 저장 위치를 정하고 필요한 폴더를 만듭니다.
    /// </summary>
    public void Prepare()
    {
        string solution = FindSolution();
        string root = Directory.GetParent(solution).FullName;
        Dataset = Path.Combine(root, "Dataset");
        TestImages = Path.Combine(root, "TestImages");

        string webFolder = FindWebFolder(solution);
        ModelFilePath = ModelConfig.GetModelPath(webFolder);

        // 학습할 종류만 폴더로 만들어 목록과 폴더 이름을 맞춘다.
        foreach (AnimalType animal in Enum.GetValues<AnimalType>())
        {
            if (animal == AnimalType.Unknown)
            {
                continue;
            }
            Directory.CreateDirectory(Path.Combine(Dataset, animal.ToString()));
        }
        Directory.CreateDirectory(TestImages);
        Directory.CreateDirectory(Path.GetDirectoryName(ModelFilePath));

        // TensorFlow가 한글 사용자 폴더를 쓰지 않도록 영문 캐시 폴더를 임시 경로로 지정한다.
        string cacheRoot = Path.Combine(root, "Cache");
        TrainingCacheFolder = Path.Combine(cacheRoot, "Training");
        Directory.CreateDirectory(TrainingCacheFolder);
        Environment.SetEnvironmentVariable("TEMP", cacheRoot);
        Environment.SetEnvironmentVariable("TMP", cacheRoot);

        Console.WriteLine($"Dataset: {Dataset}");
        Console.WriteLine($"Cache:   {TrainingCacheFolder}");
        Console.WriteLine($"Model:   {ModelFilePath}");
    }

    /// <summary>
    /// 실행 폴더부터 상위 폴더로 올라가며 솔루션(.sln) 위치를 찾습니다.
    /// </summary>
    private static string FindSolution()
    {
        DirectoryInfo folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null)
        {
            if (Directory.GetFiles(folder.FullName, "*.sln").Length > 0)
            {
                return folder.FullName;
            }
            folder = folder.Parent;
        }
        throw new Exception("솔루션(.sln) 파일을 찾지 못했습니다. 프로젝트 폴더 구조를 확인하세요.");
    }

    /// <summary>
    /// 솔루션 하위 폴더에서 웹 프로젝트(Microsoft.NET.Sdk.Web)를 동적으로 찾습니다.
    /// </summary>
    private static string FindWebFolder(string solution)
    {
        foreach (string csproj in Directory.GetFiles(solution, "*.csproj", SearchOption.AllDirectories))
        {
            if (File.ReadAllText(csproj).Contains("Microsoft.NET.Sdk.Web"))
            {
                return Path.GetDirectoryName(csproj);
            }
        }
        throw new Exception("웹 프로젝트(Microsoft.NET.Sdk.Web)를 찾지 못했습니다.");
    }
}
