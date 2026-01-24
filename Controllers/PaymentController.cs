using Microsoft.AspNetCore.Mvc;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("initiate")]
    public async Task<IActionResult> Initiate(PaymentDto dto)
    {
        var token = await _paymentService.InitiatePaymentAsync(dto.OrderId, dto.Amount);
        return Ok(new { Token = token });
    }

    [HttpPost("confirm/{token}")]
    public async Task<IActionResult> Confirm(string token)
    {
        var success = await _paymentService.ConfirmPaymentAsync(token);
        return Ok(new { Success = success });
    }
}
