using CustomerOrderSystem.Application.DTOs.Orders;
using CustomerOrderSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerOrderSystem.API.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request)
    {
        try
        {
            OrderResponse order = await _orderService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<OrderResponse> orders = await _orderService.GetAllAsync();
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        OrderResponse? order = await _orderService.GetByIdAsync(id);

        if (order == null)
        {
            return NotFound(new { message = "Order not found." });
        }

        return Ok(order);
    }
}