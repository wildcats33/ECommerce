using System.Security.Claims;
using ApparelStore.Core.DTOs;
using ApparelStore.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApparelStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var cart = await _cartService.GetCartByUserIdAsync(userId);
        if (cart == null)
            return Ok(new CartDto { UserId = userId, Items = new List<CartItemDto>() });

        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartDto addToCartDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var cart = await _cartService.AddToCartAsync(userId, addToCartDto);
        return Ok(cart);
    }

    [HttpPut("items/{itemId}")]
    public async Task<ActionResult<CartDto>> UpdateCartItem(int itemId, [FromBody] UpdateCartItemDto updateDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var cart = await _cartService.UpdateCartItemAsync(userId, itemId, updateDto);
        if (cart == null)
            return NotFound();

        return Ok(cart);
    }

    [HttpDelete("items/{itemId}")]
    public async Task<ActionResult> RemoveCartItem(int itemId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        var result = await _cartService.RemoveCartItemAsync(userId, itemId);
        if (!result)
            return NotFound();

        return NoContent();
    }

    [HttpDelete]
    public async Task<ActionResult> ClearCart()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized();

        await _cartService.ClearCartAsync(userId);
        return NoContent();
    }
}
