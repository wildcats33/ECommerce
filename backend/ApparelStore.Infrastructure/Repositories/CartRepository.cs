using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using ApparelStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApparelStore.Infrastructure.Repositories;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(ApparelStoreDbContext context) : base(context)
    {
    }

    public async Task<Cart?> GetCartByUserIdAsync(string userId)
    {
        return await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                        .ThenInclude(p => p.Images)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart?> GetCartWithItemsAsync(int cartId)
    {
        return await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
            .FirstOrDefaultAsync(c => c.Id == cartId);
    }
}
