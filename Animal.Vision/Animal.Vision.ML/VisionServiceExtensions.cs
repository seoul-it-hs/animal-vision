using Animal.Vision.ML.Models;
using Animal.Vision.ML.Prediction;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.ML;

namespace Animal.Vision.ML;

/// <summary>
/// 웹 등 외부 앱의 DI(Dependency Injection) Container에 Animal.Vision 추론 서비스를 등록하는 Extension Method입니다.
/// </summary>
public static class VisionServiceExtensions
{
    /// <summary>
    /// 모델 파일이 존재하면 PredictionEnginePool을 등록하고 IVisionPredictionService를 Singleton으로 등록합니다.
    /// </summary>
    public static IServiceCollection AddAnimalVision(this IServiceCollection services, string modelFile)
    {
        // 시작할 때 모델이 있어야 감시가 시작된다. 처음 학습한 뒤에는 웹을 다시 켠다.
        if (File.Exists(modelFile))
        {
            services.AddPredictionEnginePool<ImageData, ImagePrediction>()
                .FromFile(filePath: modelFile, watchForChanges: true);
        }

        services.AddSingleton<IVisionPredictionService, VisionPredictionService>();
        return services;
    }
}
