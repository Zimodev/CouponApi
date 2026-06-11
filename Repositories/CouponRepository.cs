using CouponApi.Data;
using CouponApi.Models;
using CouponApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CouponApi.Repositories;

public class CouponRepository : ICouponRepository
{

    private readonly AppDbContext _context;
    public CouponRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<bool> ExistsByCodeAsync(string code,
    CancellationToken cancellationToken)
    {
        return await _context.Coupons
        .AnyAsync(c => c.Code == code);
    }

    public async Task AddCouponAsync(Coupon coupon,
    CancellationToken cancellationToken)
    {
        await _context.AddAsync(coupon);
    }

    public async Task<Coupon?> GetByCodeAsync(string code,
    CancellationToken cancellationToken)
    {
        return await _context.Coupons
        .SingleOrDefaultAsync(c => c.Code == code);
    }
}