using System.ComponentModel.DataAnnotations;
using System.Reflection;
using TrafficPenaltyManagement.DTOs.Common;

namespace TrafficPenaltyManagement.Models.Common;

/// <summary>
/// Enum değerlerini Display attribute'undaki Türkçe etiketlerle eşleştirir.
/// </summary>
public static class EnumHelper
{
    public static string GetLabel<TEnum>(TEnum value)
        where TEnum : struct, Enum
    {
        var member = typeof(TEnum)
            .GetMember(value.ToString())
            .FirstOrDefault();

        var display = member?
            .GetCustomAttribute<DisplayAttribute>();

        return display?.Name ?? value.ToString();
    }

    public static List<EnumOptionDto> GetOptions<TEnum>()
        where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Select(value => new EnumOptionDto
            {
                Value = Convert.ToInt32(value),
                Name = value.ToString(),
                Label = GetLabel(value)
            })
            .ToList();
    }
}
