namespace CouponApi.Exceptions;

public class DuplicateCouponCodeException : Exception
{
    public DuplicateCouponCodeException(string code)
        : base($"Coupon '{code}' already exists.") { }
}