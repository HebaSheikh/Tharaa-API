using Microsoft.AspNetCore.Mvc;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserOrders(Guid userId)
    {
        var orders = await _orderService.GetUserOrdersAsync(userId);
        return Ok(orders);
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderDetails(Guid orderId)
    {
        var order = await _orderService.GetOrderDetailsAsync(orderId);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderDto dto)
    {
        await _orderService.CreateOrderAsync(dto);
        return Ok(dto);
    }
}
