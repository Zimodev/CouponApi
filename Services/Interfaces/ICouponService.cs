using CouponApi.Dtos.Requests;
using CouponApi.Dtos.Responses;

namespace CouponApi.Services.Interfaces;

public interface ICouponService
{
    Task<CreateCouponResponseDto> CreateCouponAsync
    (CreateCouponRequestDto request,
    CancellationToken cancellationToken= default);

    Task<ValidateCouponResponseDto> ValidateCouponAsync
    (ValidateCouponRequestDto request,
    CancellationToken cancellationToken= default);
}