using Animal.Vision.ML.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace Animal.Vision.ML.Prediction;

/// <summary>
/// ML.NET의 원본 출력 배열을 사람이 읽기 쉬운 PredictionResult 객체로 변환합니다.
/// </summary>
internal static class PredictionConverter
{
    /// <summary>
    /// 모델 Schema에서 Label 이름을 읽어 점수 배열과 짝짓고 최고점 동물을 선택합니다.
    /// </summary>
    public static PredictionResult CreateResult(
        ImagePrediction output, DataViewSchema schema, double inferenceMilliseconds)
    {
        if (output.Score.Length == 0)
        {
            throw new Exception("모델이 점수를 반환하지 않았습니다.");
        }

        List<string> labels = ReadLabelNames(schema);
        if (labels.Count != output.Score.Length)
        {
            throw new Exception("동물 이름과 점수의 개수가 다릅니다. 모델을 다시 학습해 주세요.");
        }

        // 모델이 알려 준 순서대로 이름과 점수를 한 번만 짝짓는다.
        AnimalScore[] scores = new AnimalScore[output.Score.Length];
        for (int i = 0; i < output.Score.Length; i++)
        {
            string label = labels[i];
            scores[i] = new AnimalScore(FindAnimalType(label), output.Score[i], label);
        }

        // 점수가 가장 높은 동물을 고른다. 동점이면 먼저 나온 동물을 유지한다.
        AnimalScore best = scores.MaxBy(animal => animal.Score);
        return new PredictionResult(scores, best, inferenceMilliseconds);
    }

    /// <summary>
    /// 모델에만 있는 이름은 원문으로 표시할 수 있게 Unknown으로 구분합니다.
    /// </summary>
    private static AnimalType FindAnimalType(string modelLabel) =>
        Enum.TryParse(modelLabel, out AnimalType animal) ? animal : AnimalType.Unknown;

    /// <summary>
    /// 모델의 PredictedLabel 열에 저장된 동물 이름 목록을 읽습니다.
    /// </summary>
    /// <remarks>GetKeyValues는 ref로 넘긴 VBuffer에 모델 내부 Label 목록을 채워 돌려줍니다.</remarks>
    internal static List<string> ReadLabelNames(DataViewSchema schema)
    {
        VBuffer<ReadOnlyMemory<char>> values = default;
        schema[ModelConfig.PredictedLabel].GetKeyValues(ref values);

        List<string> names = new List<string>();
        foreach (var name in values.DenseValues())
        {
            names.Add(name.ToString());
        }
        return names;
    }
}
