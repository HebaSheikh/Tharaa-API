using Microsoft.AspNetCore.Mvc;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(Guid userId)
    {
        var cart = await _cartService.GetCartAsync(userId);
        return Ok(cart);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddItem(CartItemDto dto)
    {
        await _cartService.AddItemAsync(dto);
        return Ok(dto);
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateItem(CartItemDto dto)
    {
        await _cartService.UpdateItemAsync(dto);
        return Ok(dto);
    }

    [HttpDelete("remove/{productId}/{userId}")]
    public async Task<IActionResult> RemoveItem(Guid productId, Guid userId)
    {
        await _cartService.RemoveItemAsync(productId, userId);
        return Ok();
    }
}
