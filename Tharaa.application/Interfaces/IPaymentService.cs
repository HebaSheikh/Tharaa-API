using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<string> InitiatePaymentAsync(Guid orderId, decimal amount);
        Task<bool> ConfirmPaymentAsync(string token);
    }
}
