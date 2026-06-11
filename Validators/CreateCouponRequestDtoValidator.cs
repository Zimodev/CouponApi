using CouponApi.Dtos.Requests;
using CouponApi.Models;
using FluentValidation;

namespace CouponApi.Validators;

public class CreateCouponRequestDtoValidator :
AbstractValidator<CreateCouponRequestDto>
{
    public CreateCouponRequestDtoValidator()
    {
        RuleFor(x => x.Code)
        .NotEmpty().WithMessage("this field is required")
        .MinimumLength(2)
        .MaximumLength(50);

        RuleFor(x => x.DiscountType)
        .IsInEnum()
        .WithMessage("enum should be just FixedAmount or Percentage.");

        RuleFor(x => x.Value)
        .InclusiveBetween(1, 100)
        .When(x => x.DiscountType == DiscountType.Percentage)
        .WithMessage("Percentage discount value must be between 1 and 100.");

        RuleFor(x => x.Value)
        .GreaterThan(0)
        .When(x => x.DiscountType == DiscountType.FixedAmount)
        .WithMessage("Fixed amount discount value must be greater than 0.");

        RuleFor(x => x.MinPurchaseAmount)
        .GreaterThan(0)
        .When(x => x.MinPurchaseAmount.HasValue)
        .WithMessage("MinPurchaseAmount cannot be negative.");

        RuleFor(x => x.ExpirationDate)
        .GreaterThan(_ => DateTime.UtcNow)
        .WithMessage("ExpirationDate must be in the future.");

    }
}