using Animal.Vision.ML.Models;
using Microsoft.Extensions.ML;
using System.Diagnostics;

namespace Animal.Vision.ML.Prediction;

/// <summary>
/// PredictionEnginePool을 사용해 여러 요청에서도 안전하게 사진을 판별하는 서비스입니다.
/// </summary>
internal class VisionPredictionService : IVisionPredictionService
{
    private readonly PredictionEnginePool<ImageData, ImagePrediction> _pool;

    /// <inheritdoc />
    public bool HasPredictionEngine { get; }

    /// <summary>
    /// 모델 파일이 없을 때는 pool이 null로 전달되어 업로드를 잠시 막습니다.
    /// </summary>
    public VisionPredictionService(PredictionEnginePool<ImageData, ImagePrediction> pool = null)
    {
        _pool = pool;
        HasPredictionEngine = pool != null;
    }

    /// <inheritdoc />
    /// <remarks>예외를 여기서 삼키지 않고 finally로 엔진만 반납한 뒤, 호출한 UI 계층에서 오류를 처리하도록 그대로 전달합니다.</remarks>
    public PredictionResult Predict(byte[] imageBytes)
    {
        if (!HasPredictionEngine)
        {
            throw new Exception("학습 후 웹을 다시 시작해 주세요.");
        }

        // PredictionEngine은 스레드 안전(Thread-safe)하지 않으므로 동시 요청을 대비해 Pool에서 엔진을 빌려 쓴다.
        var engine = _pool.GetPredictionEngine();
        try
        {
            ImageData input = new ImageData { Image = imageBytes };

            Stopwatch timer = Stopwatch.StartNew();
            ImagePrediction output = engine.Predict(input);
            timer.Stop();

            // 같은 엔진에서 읽은 이름과 예측 결과를 짝지어 모델 교체에 대비한다.
            return PredictionConverter.CreateResult(
                output, engine.OutputSchema, timer.Elapsed.TotalMilliseconds);
        }
        finally
        {
            // 오류가 생겨도 빌린 엔진을 반납해야 다음 요청에서 재사용할 수 있다.
            _pool.ReturnPredictionEngine(engine);
        }
    }
}
