using ApparelStore.Core.Entities;

namespace ApparelStore.Core.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
    Task<Order?> GetOrderWithDetailsAsync(int orderId);
    Task<Order?> GetOrderByNumberAsync(string orderNumber);
}
