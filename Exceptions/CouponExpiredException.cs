namespace CouponApi.Exceptions;

public class CouponExpiredException : Exception
{
    public CouponExpiredException()
        : base("Coupon has expired.") { }
}