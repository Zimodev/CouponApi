namespace CouponApi.Exceptions;

public class MinimumPurchaseAmountException : Exception
{
    public MinimumPurchaseAmountException(decimal amount)
        : base($"Minimum purchase amount is {amount}.") { }
}