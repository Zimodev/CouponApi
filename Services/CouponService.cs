using CouponApi.Dtos.Requests;
using CouponApi.Dtos.Responses;
using CouponApi.Exceptions;
using CouponApi.Models;
using CouponApi.Services.Interfaces;
using CouponApi.UnitOfWork.Interfaces;

namespace CouponApi.Services;

public class CouponService : ICouponService
{
    private readonly IUnitOfWork _unitOfWork;

    public CouponService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateCouponResponseDto> CreateCouponAsync(
        CreateCouponRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var existingCoupon = await _unitOfWork.Coupons
            .GetByCodeAsync(request.Code, cancellationToken);

        if (existingCoupon is not null)
        {
            throw new DuplicateCouponCodeException(request.Code);
        }

        var coupon = new Coupon
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            DiscountType = request.DiscountType,
            Value = request.Value,
            MinPurchaseAmount = request.MinPurchaseAmount,
            ExpirationDate = request.ExpirationDate,

            IsActive = true,
            CreationDate = DateTime.UtcNow
        };

        await _unitOfWork.Coupons
            .AddCouponAsync(coupon, cancellationToken);

        await _unitOfWork
            .SaveChangesAsync(cancellationToken);

        return new CreateCouponResponseDto
        {
            Id = coupon.Id,
            Code = coupon.Code,
            DiscountType = coupon.DiscountType,
            Value = coupon.Value,
            MinPurchaseAmount = coupon.MinPurchaseAmount,
            ExpirationDate = coupon.ExpirationDate
        };
    }

    public async Task<ValidateCouponResponseDto> ValidateCouponAsync(
        ValidateCouponRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var coupon = await _unitOfWork.Coupons
            .GetByCodeAsync(request.CouponCode, cancellationToken);

        if (coupon is null)
        {
            throw new CouponNotFoundException(request.CouponCode);
        }

        if (!coupon.IsActive)
        {
            throw new CouponInactiveException();
        }

        if (coupon.ExpirationDate <= DateTime.UtcNow)
        {
            throw new CouponExpiredException();
        }

        if (coupon.MinPurchaseAmount.HasValue &&
            request.PurchaseAmount < coupon.MinPurchaseAmount.Value)
        {
            throw new MinimumPurchaseAmountException(
                coupon.MinPurchaseAmount.Value);
        }

        decimal discountAmount;

        if (coupon.DiscountType == DiscountType.Percentage)
        {
            discountAmount =
                request.PurchaseAmount * coupon.Value / 100;
        }
        else
        {
            discountAmount = coupon.Value;
        }

        var finalPrice = request.PurchaseAmount - discountAmount;

        if (finalPrice < 0)
        {
            finalPrice = 0;
        }

        return new ValidateCouponResponseDto
        {
            DiscountAmount = discountAmount,
            FinalPrice = finalPrice
        };
    }
}