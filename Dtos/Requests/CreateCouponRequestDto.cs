using CouponApi.Models;

namespace CouponApi.Dtos.Requests;

public record CreateCouponRequestDto
{
    public required string Code { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal Value { get; set; }
    public decimal? MinPurchaseAmount { get; set; }
    public DateTime ExpirationDate { get; set; }
}