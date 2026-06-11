using CouponApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CouponApi.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        if(await context.Coupons.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;
        var coupons = new List<Coupon>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Code = "Test0",
                DiscountType = DiscountType.Percentage,
                Value = 25,
                MinPurchaseAmount = 700000,
                ExpirationDate = now.AddDays(5),
                IsActive = true,
                CreationDate = now
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "Test1",
                DiscountType = DiscountType.FixedAmount,
                Value = 300000,
                MinPurchaseAmount = 1000000,
                ExpirationDate = now.AddDays(-3),
                IsActive = true,
                CreationDate = now.AddDays(-33)
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "Test2",
                DiscountType = DiscountType.Percentage,
                Value = 45,
                MinPurchaseAmount = 17000000,
                ExpirationDate = now.AddDays(30),
                IsActive = true,
                CreationDate = now
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "Test3",
                DiscountType = DiscountType.Percentage,
                Value = 30,
                MinPurchaseAmount = 20000000,
                ExpirationDate = now.AddDays(10),
                IsActive = false,
                CreationDate = now
            },

            new()
            {
                Id = Guid.NewGuid(),
                Code = "Test4",
                DiscountType = DiscountType.FixedAmount,
                Value = 2500000,
                MinPurchaseAmount = 50000000,
                ExpirationDate = now.AddDays(30),
                IsActive = true,
                CreationDate = now
            }
        };

        await context.Coupons.AddRangeAsync(coupons);
        await context.SaveChangesAsync();
    }
}