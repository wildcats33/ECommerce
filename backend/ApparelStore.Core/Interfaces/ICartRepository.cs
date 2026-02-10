using ApparelStore.Core.Entities;

namespace ApparelStore.Core.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetCartByUserIdAsync(string userId);
    Task<Cart?> GetCartWithItemsAsync(int cartId);
}
