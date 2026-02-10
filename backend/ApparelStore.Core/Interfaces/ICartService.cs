using ApparelStore.Core.DTOs;

namespace ApparelStore.Core.Interfaces;

public interface ICartService
{
    Task<CartDto?> GetCartByUserIdAsync(string userId);
    Task<CartDto> AddToCartAsync(string userId, AddToCartDto addToCartDto);
    Task<CartDto?> UpdateCartItemAsync(string userId, int cartItemId, UpdateCartItemDto updateDto);
    Task<bool> RemoveCartItemAsync(string userId, int cartItemId);
    Task<bool> ClearCartAsync(string userId);
}
