using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(Guid userId);
        Task AddItemAsync(CartItemDto item);
        Task UpdateItemAsync(CartItemDto item);
        Task RemoveItemAsync(Guid productId, Guid userId);
    }
}
