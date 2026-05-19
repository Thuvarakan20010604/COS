using CustomerOrderSystem.Application.DTOs.Orders;

namespace CustomerOrderSystem.Application.Interfaces.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request);

    Task<List<OrderResponse>> GetAllAsync();

    Task<OrderResponse?> GetByIdAsync(int id);
}