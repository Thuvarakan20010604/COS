using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Order> AddAsync(Order order);

    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int id);
}