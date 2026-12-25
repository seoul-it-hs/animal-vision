using Animal.Vision.ML;
using Animal.Vision.ML.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace Animal.Vision.Web.Components.Pages;

/// <summary>
/// Home.razor 화면의 상태와 사진 업로드·판별 동작을 담당하는 partial Class입니다.
/// </summary>
public partial class Home
{
    // Unknown의 표시 이름은 Reflection으로 한 번만 읽어 재사용한다.
    private static readonly string s_unknownName = AnimalType.Unknown.GetDisplayName();

    private string _preview = "";
    private string _error = "";
    // 2종류 분류(합 100%)에서 최고점은 항상 50% 이상이므로 슬라이더는 50~99%, 기본값은 70%로 둔다.
    private int _thresholdPercent = 70;
    private bool _isAnalyzing;
    private PredictionResult _result;

    /// <summary>
    /// 분석 중이거나 모델이 없을 때 사진 선택을 막습니다.
    /// </summary>
    private bool IsInputDisabled => _isAnalyzing || !Vision.HasPredictionEngine;

    /// <summary>
    /// 판별 결과가 사용자가 정한 신뢰도 기준보다 낮은지 확인합니다.
    /// </summary>
    private bool IsBelowThreshold => _result != null && _result.Best.Percentage < _thresholdPercent;

    /// <summary>
    /// 선택한 사진을 읽고 검사한 뒤 화면이 멈추지 않도록 별도 작업(Task.Run)에서 판별합니다.
    /// </summary>
    private async Task UploadAsync(InputFileChangeEventArgs args)
    {
        if (IsInputDisabled)
        {
            return;
        }

        _isAnalyzing = true;
        _error = "";
        _result = null;
        _preview = "";
        try
        {
            IBrowserFile file = args.File;
            // 너무 큰 사진은 읽기 전에 안내하고 선택 화면으로 돌아간다.
            if (file.Size > ImageValidator.MaxFileBytes)
            {
                _error = $"사진은 {ImageValidator.MaxFileSizeMB}MB까지 선택할 수 있습니다.";
                return;
            }

            byte[] imageBytes = await ReadImageAsync(file);
            if (!ImageValidator.IsValid(file.Name, imageBytes))
            {
                _error = "JPG·PNG 형식인지와 파일 손상 여부를 확인해 주세요.";
                return;
            }

            // 추론이 끝나기 전에 사용자가 고른 사진부터 화면에 보여 준다.
            _preview = MakePreview(imageBytes, ImageValidator.GetMimeType(file.Name));
            StateHasChanged();
            _result = await Task.Run(() => Vision.Predict(imageBytes));
        }
        catch
        {
            _preview = "";
            _error = "판별에 실패했습니다. 사진 형식과 모델 파일을 확인해 주세요.";
        }
        finally
        {
            // 실패한 경우에도 다시 사진을 고를 수 있게 한다.
            _isAnalyzing = false;
        }
    }

    /// <summary>
    /// 사진 크기만큼 배열을 준비하고 서버 읽기 한도를 적용해 Byte를 읽습니다.
    /// </summary>
    private async Task<byte[]> ReadImageAsync(IBrowserFile file)
    {
        byte[] imageBytes = new byte[file.Size];
        using var stream = file.OpenReadStream(maxAllowedSize: ImageValidator.MaxFileBytes);
        await stream.ReadExactlyAsync(imageBytes);
        return imageBytes;
    }

    /// <summary>
    /// 사진을 Base64 문자열로 바꿔 서버에 저장하지 않고도 미리 볼 수 있게 합니다.
    /// </summary>
    private string MakePreview(byte[] imageBytes, string mimeType) =>
        $"data:{mimeType};base64,{Convert.ToBase64String(imageBytes)}";

    /// <summary>
    /// 현재 상태에 따라 사진 선택 버튼의 안내 문구를 반환합니다.
    /// </summary>
    private string ButtonText
    {
        get
        {
            if (_isAnalyzing)
            {
                return "판별 중…";
            }
            return _preview == "" ? "사진 선택하기" : "다른 사진 선택";
        }
    }

    /// <summary>
    /// 등록된 동물은 Reflection으로 읽은 표시 이름을, 미등록 동물은 모델의 원래 이름을 반환합니다.
    /// </summary>
    private string KoreanName(AnimalScore animal) =>
        animal.Type == AnimalType.Unknown ? animal.ModelLabel : animal.Type.GetDisplayName();

    /// <summary>
    /// 최고점으로 선택된 동물 항목에만 강조 CSS Class를 적용합니다.
    /// </summary>
    private string BarClass(AnimalScore animal) =>
        animal == _result.Best ? "best" : "";

    /// <summary>
    /// 백분율 점수를 소수 둘째 자리까지 문자열로 표시합니다.
    /// </summary>
    private string PercentText(double percent) => $"{percent:F2}%";
}
