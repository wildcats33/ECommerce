using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;

namespace ApparelStore.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderDto> CreateOrderAsync(string userId, CreateOrderDto createOrderDto)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("Cart is empty");

        var order = new Order
        {
            OrderNumber = GenerateOrderNumber(),
            UserId = userId,
            ShippingAddressId = createOrderDto.ShippingAddressId,
            BillingAddressId = createOrderDto.BillingAddressId ?? createOrderDto.ShippingAddressId,
            PaymentMethod = createOrderDto.PaymentMethod,
            Status = "Pending",
            PaymentStatus = "Pending"
        };

        decimal subtotal = 0;

        foreach (var cartItem in cart.Items)
        {
            var price = cartItem.ProductVariant.Product.SalePrice ?? cartItem.ProductVariant.Product.Price;
            var totalPrice = price * cartItem.Quantity;
            subtotal += totalPrice;

            var orderItem = new OrderItem
            {
                ProductVariantId = cartItem.ProductVariantId,
                Quantity = cartItem.Quantity,
                UnitPrice = price,
                TotalPrice = totalPrice
            };

            order.Items.Add(orderItem);

            // Update stock
            cartItem.ProductVariant.StockQuantity -= cartItem.Quantity;
        }

        order.SubTotal = subtotal;
        order.ShippingCost = CalculateShipping(subtotal);
        order.Tax = CalculateTax(subtotal);
        order.Total = order.SubTotal + order.ShippingCost + order.Tax;

        await _unitOfWork.Orders.AddAsync(order);
        
        // Clear cart
        cart.Items.Clear();
        
        await _unitOfWork.SaveChangesAsync();

        var createdOrder = await _unitOfWork.Orders.GetOrderWithDetailsAsync(order.Id);
        return MapToDto(createdOrder!);
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId, string userId)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
        
        if (order == null || order.UserId != userId)
            return null;

        return MapToDto(order);
    }

    public async Task<OrderDto?> GetOrderByNumberAsync(string orderNumber)
    {
        var order = await _unitOfWork.Orders.GetOrderByNumberAsync(orderNumber);
        return order != null ? MapToDto(order) : null;
    }

    public async Task<bool> CancelOrderAsync(int orderId, string userId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        
        if (order == null || order.UserId != userId)
            return false;

        if (order.Status != "Pending" && order.Status != "Processing")
            return false;

        order.Status = "Cancelled";
        order.CancelledDate = DateTime.UtcNow;

        await _unitOfWork.Orders.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
    }

    private decimal CalculateShipping(decimal subtotal)
    {
        return subtotal > 100 ? 0 : 9.99m;
    }

    private decimal CalculateTax(decimal subtotal)
    {
        return subtotal * 0.08m; // 8% tax
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            UserId = order.UserId,
            SubTotal = order.SubTotal,
            ShippingCost = order.ShippingCost,
            Tax = order.Tax,
            Total = order.Total,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus,
            PaymentMethod = order.PaymentMethod,
            OrderDate = order.OrderDate,
            ShippingAddress = order.ShippingAddress != null ? new AddressDto
            {
                Id = order.ShippingAddress.Id,
                FirstName = order.ShippingAddress.FirstName,
                LastName = order.ShippingAddress.LastName,
                Street = order.ShippingAddress.Street,
                Street2 = order.ShippingAddress.Street2,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                PostalCode = order.ShippingAddress.PostalCode,
                Country = order.ShippingAddress.Country
            } : null,
            Items = order.Items.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductName = oi.ProductVariant.Product.Name,
                Size = oi.ProductVariant.Size,
                Color = oi.ProductVariant.Color,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice,
                TotalPrice = oi.TotalPrice,
                ImageUrl = oi.ProductVariant.Product.Images.FirstOrDefault(img => img.IsPrimary)?.ImageUrl
            }).ToList()
        };
    }
}
