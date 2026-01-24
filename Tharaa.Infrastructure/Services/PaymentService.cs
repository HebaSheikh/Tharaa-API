using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

public class PaymentService : IPaymentService
{
    private readonly Dictionary<string, bool> _paymentTokens = new();

    public Task<string> InitiatePaymentAsync(Guid orderId, decimal amount)
    {
        var token = Guid.NewGuid().ToString();
        _paymentTokens[token] = false; // Pending
        return Task.FromResult(token);
    }

    public Task<bool> ConfirmPaymentAsync(string token)
    {
        if (_paymentTokens.ContainsKey(token))
        {
            _paymentTokens[token] = true; // Completed
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }
}
