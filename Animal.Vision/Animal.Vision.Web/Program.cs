using Animal.Vision.ML;
using Animal.Vision.Web;
using Animal.Vision.Web.Components;

// 다른 폴더에서 실행해도 이 웹 앱의 CSS와 모델을 읽도록 기준 폴더를 정한다.
string webFolder = WebFolders.FindWebFolder();
var options = new WebApplicationOptions
{
    Args = args,
    ContentRootPath = webFolder
};
var builder = WebApplication.CreateBuilder(options);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Animal.Vision.ML의 Extension Method로 모델 감시와 추론 서비스를 한 줄에 등록한다.
string modelFile = ModelConfig.GetModelPath(webFolder);
builder.Services.AddAnimalVision(modelFile);

var app = builder.Build();

// 정적 파일과 화면 이벤트를 준비하고 웹 서버를 시작한다.
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
