using CouponApi.Models;

namespace CouponApi.Repositories.Interfaces;

public interface ICouponRepository
{
    Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken);
    Task AddCouponAsync(Coupon coupon, CancellationToken cancellationToken);
    Task<Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken);
}