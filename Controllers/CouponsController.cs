using CouponApi.Dtos.Requests;
using CouponApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CouponApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CouponsController : ControllerBase
{
    private readonly ICouponService _couponService;

    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCoupon(
        [FromBody] CreateCouponRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.CreateCouponAsync(
            request,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            result);
    }

    [HttpPost("validate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ValidateCoupon(
        [FromBody] ValidateCouponRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.ValidateCouponAsync(
            request,
            cancellationToken);

        return Ok(result);
    }
}