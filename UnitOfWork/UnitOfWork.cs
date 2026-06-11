using CouponApi.Data;
using CouponApi.Repositories.Interfaces;
using CouponApi.UnitOfWork.Interfaces;

namespace CouponApi.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public ICouponRepository Coupons{get;}

    public UnitOfWork(AppDbContext context, ICouponRepository couponRepository)
    {
        _context = context;
        Coupons = couponRepository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync();
    }
}