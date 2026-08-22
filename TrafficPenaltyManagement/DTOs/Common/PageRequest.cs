using System.ComponentModel.DataAnnotations;

namespace TrafficPenaltyManagement.DTOs.Common;

public abstract class PageRequest
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    [Range(1, int.MaxValue,
        ErrorMessage = "Sayfa numarası 1 veya daha büyük olmalıdır.")]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageSize,
        ErrorMessage = "Sayfa boyutu 1 ile 100 arasında olmalıdır.")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize
            ? MaxPageSize
            : value;
    }
}
