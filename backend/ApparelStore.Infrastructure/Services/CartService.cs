using ApparelStore.Core.DTOs;
using ApparelStore.Core.Entities;
using ApparelStore.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApparelStore.Infrastructure.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CartDto?> GetCartByUserIdAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return cart != null ? MapToDto(cart) : null;
    }

    public async Task<CartDto> AddToCartAsync(string userId, AddToCartDto addToCartDto)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductVariantId == addToCartDto.ProductVariantId);

        if (existingItem != null)
        {
            existingItem.Quantity += addToCartDto.Quantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductVariantId = addToCartDto.ProductVariantId,
                Quantity = addToCartDto.Quantity
            };
            cart.Items.Add(cartItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        // Reload with details
        cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return MapToDto(cart!);
    }

    public async Task<CartDto?> UpdateCartItemAsync(string userId, int cartItemId, UpdateCartItemDto updateDto)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null) return null;

        var cartItem = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (cartItem == null) return null;

        cartItem.Quantity = updateDto.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();

        // Reload with details
        cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        return MapToDto(cart!);
    }

    public async Task<bool> RemoveCartItemAsync(string userId, int cartItemId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null) return false;

        var cartItem = cart.Items.FirstOrDefault(i => i.Id == cartItemId);
        if (cartItem == null) return false;

        cart.Items.Remove(cartItem);
        cart.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ClearCartAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null) return false;

        cart.Items.Clear();
        cart.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static CartDto MapToDto(Cart cart)
    {
        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Items = cart.Items.Select(i => new CartItemDto
            {
                Id = i.Id,
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductVariant.Product.Name,
                Size = i.ProductVariant.Size,
                Color = i.ProductVariant.Color,
                Price = i.ProductVariant.Product.SalePrice ?? i.ProductVariant.Product.Price,
                Quantity = i.Quantity,
                ImageUrl = i.ProductVariant.Product.Images.FirstOrDefault(img => img.IsPrimary)?.ImageUrl
            }).ToList()
        };
    }
}
