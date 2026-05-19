using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product> AddAsync(Product product);

    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task UpdateAsync(Product product);
}