namespace CouponApi.Exceptions;

public class CouponInactiveException : Exception
{
    public CouponInactiveException()
        : base("Coupon is inactive.") { }
}