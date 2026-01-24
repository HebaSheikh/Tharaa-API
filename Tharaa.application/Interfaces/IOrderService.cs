using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId);
        Task<OrderDto> GetOrderDetailsAsync(Guid orderId);
        Task CreateOrderAsync(OrderDto order);
    }
}
