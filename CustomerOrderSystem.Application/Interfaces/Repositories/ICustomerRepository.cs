using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<Customer> AddAsync(Customer customer);

    Task<List<Customer>> GetAllAsync();

    Task<Customer?> GetByIdAsync(int id);
}