namespace CouponApi.Dtos.Responses;

public record ValidateCouponResponseDto
{
    public decimal DiscountAmount {get; set;}
    public decimal FinalPrice {get; set;}
}