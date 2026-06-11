using CouponApi.Repositories.Interfaces;

namespace CouponApi.UnitOfWork.Interfaces;

public interface IUnitOfWork
{
    ICouponRepository Coupons{get;}

    Task<int> SaveChangesAsync(CancellationToken cancellationToken=default);
}