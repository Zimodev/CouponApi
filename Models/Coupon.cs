namespace CouponApi.Models;

public class Coupon
{
    public Guid Id {get; set;}
    public required string Code {get; set;}
    public DiscountType DiscountType {get; set;}
    public decimal Value {get; set;}
    public decimal? MinPurchaseAmount {get; set;}
    public DateTime ExpirationDate {get; set;}
    public bool IsActive {get; set;}
    public DateTime CreationDate {get; set;}
}