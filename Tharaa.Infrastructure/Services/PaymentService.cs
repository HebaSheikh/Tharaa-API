using System.Collections.Concurrent;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

/// <summary>
/// Simulated payment provider: tokens are kept in memory and no money ever moves.
/// The store is static so a token issued in one request can be confirmed in another.
/// </summary>
public class PaymentService : IPaymentService
{
    private static readonly ConcurrentDictionary<string, bool> _paymentTokens = new();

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
