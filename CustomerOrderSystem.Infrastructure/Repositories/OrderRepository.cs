using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private static readonly List<Order> Orders = new List<Order>();
    private static int _nextId = 1;

    public Task<Order> AddAsync(Order order)
    {
        order.Id = _nextId;
        _nextId++;

        Orders.Add(order);

        return Task.FromResult(order);
    }

    public Task<List<Order>> GetAllAsync()
    {
        return Task.FromResult(Orders);
    }

    public Task<Order?> GetByIdAsync(int id)
    {
        Order? order = Orders.FirstOrDefault(o => o.Id == id);

        return Task.FromResult(order);
    }
}