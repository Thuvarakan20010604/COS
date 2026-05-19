using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private static readonly List<Customer> Customers = new List<Customer>();
    private static int _nextId = 1;

    public Task<Customer> AddAsync(Customer customer)
    {
        customer.Id = _nextId;
        _nextId++;

        Customers.Add(customer);

        return Task.FromResult(customer);
    }

    public Task<List<Customer>> GetAllAsync()
    {
        return Task.FromResult(Customers);
    }

    public Task<Customer?> GetByIdAsync(int id)
    {
        Customer? customer = Customers.FirstOrDefault(c => c.Id == id);

        return Task.FromResult(customer);
    }
}