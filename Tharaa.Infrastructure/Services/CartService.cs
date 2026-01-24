using Microsoft.EntityFrameworkCore;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;
using Tharaa.Domain.Entities;

public class CartService : ICartService
{
    private readonly TharaaDbContext _context;

    public CartService(TharaaDbContext context)
    {
        _context = context;
    }

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var items = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
        return new CartDto
        {
            UserId = userId,
            Items = items.Select(i => new CartItemDto { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
        };
    }

    public async Task AddItemAsync(CartItemDto dto)
    {
        var item = new CartItem { Id = Guid.NewGuid(), ProductId = dto.ProductId, Quantity = dto.Quantity, UserId = dto.ProductId };
        _context.CartItems.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateItemAsync(CartItemDto dto)
    {
        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.ProductId == dto.ProductId && c.UserId == dto.ProductId);
        if (item == null) return;

        item.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(Guid productId, Guid userId)
    {
        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.ProductId == productId && c.UserId == userId);
        if (item == null) return;

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
    }
}
