namespace CouponApi.Dtos.Requests;

public record ValidateCouponRequestDto
{
    public required string CouponCode {get; set;}
    public decimal PurchaseAmount {get; set;}
}