using System.ComponentModel;
using System.Reflection;

namespace Animal.Vision.ML.Models;

/// <summary>
/// 분류할 동물 종류입니다. 각 항목 이름은 Dataset의 폴더 이름과 같아야 합니다.
/// </summary>
public enum AnimalType
{
    /// <summary>정답을 아직 모르거나 등록되지 않은 동물입니다.</summary>
    [Description("알 수 없음")]
    Unknown,

    [Description("고양이")]
    Cat,

    [Description("강아지")]
    Dog
}

/// <summary>
/// Reflection을 사용해 AnimalType의 [Description] 표시 이름을 읽는 Extension Method입니다.
/// </summary>
public static class AnimalTypeExtensions
{
    /// <summary>
    /// 열거형 항목에 붙은 [Description] Attribute 값을 Reflection으로 읽어 반환합니다.
    /// </summary>
    public static string GetDisplayName(this AnimalType animalType)
    {
        string name = animalType.ToString();
        FieldInfo field = typeof(AnimalType).GetField(name);
        DescriptionAttribute attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? name;
    }
}
