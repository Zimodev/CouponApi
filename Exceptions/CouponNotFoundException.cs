namespace CouponApi.Exceptions;

public class CouponNotFoundException : Exception
{
    public CouponNotFoundException(string code)
        : base($"Coupon '{code}' was not found.") { }
}