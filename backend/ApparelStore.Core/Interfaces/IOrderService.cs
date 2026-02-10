using ApparelStore.Core.DTOs;

namespace ApparelStore.Core.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(string userId, CreateOrderDto createOrderDto);
    Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId);
    Task<OrderDto?> GetOrderByIdAsync(int orderId, string userId);
    Task<OrderDto?> GetOrderByNumberAsync(string orderNumber);
    Task<bool> CancelOrderAsync(int orderId, string userId);
}
