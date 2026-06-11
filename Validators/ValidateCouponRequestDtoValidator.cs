using CouponApi.Dtos.Requests;
using CouponApi.Models;
using FluentValidation;

namespace CouponApi.Validators;

public class ValidateCouponRequestDtoValidator :
AbstractValidator<ValidateCouponRequestDto>
{
    public ValidateCouponRequestDtoValidator()
    {
        RuleFor(x => x.CouponCode)
        .NotEmpty().WithMessage("this field is required");

        RuleFor(x => x.PurchaseAmount)
        .GreaterThan(0).WithMessage("purchaseAmount must be greater than 0.");
    }
}