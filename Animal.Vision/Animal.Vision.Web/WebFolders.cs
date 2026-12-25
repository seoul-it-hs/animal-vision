using System.Reflection;

namespace Animal.Vision.Web;

/// <summary>
/// 개발 환경과 배포 환경 모두에서 웹 앱의 기준 폴더를 찾습니다.
/// </summary>
public static class WebFolders
{
    /// <summary>
    /// 현재 실행 중인 Assembly 이름으로 프로젝트 파일(.csproj)을 찾아 기준 폴더를 반환합니다.
    /// </summary>
    public static string FindWebFolder()
    {
        // Reflection으로 현재 Assembly 이름을 읽어 프로젝트 이름이 바뀌어도 하드코딩 없이 찾는다.
        string projectFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.csproj";

        DirectoryInfo folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null)
        {
            string project = Path.Combine(folder.FullName, projectFile);
            if (File.Exists(project))
            {
                return folder.FullName;
            }
            folder = folder.Parent;
        }

        // 배포된 폴더에는 프로젝트 파일이 없으므로 실행 파일 옆의 모델을 사용한다.
        return AppContext.BaseDirectory;
    }
}
