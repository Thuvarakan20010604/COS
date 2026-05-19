using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private static readonly List<Product> Products = new List<Product>();
    private static int _nextId = 1;

    public Task<Product> AddAsync(Product product)
    {
        product.Id = _nextId;
        _nextId++;

        Products.Add(product);

        return Task.FromResult(product);
    }

    public Task<List<Product>> GetAllAsync()
    {
        return Task.FromResult(Products);
    }

    public Task<Product?> GetByIdAsync(int id)
    {
        Product? product = Products.FirstOrDefault(p => p.Id == id);

        return Task.FromResult(product);
    }

    public Task UpdateAsync(Product product)
    {
        Product? existingProduct = Products.FirstOrDefault(p => p.Id == product.Id);

        if (existingProduct != null)
        {
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.StockQuantity = product.StockQuantity;
        }

        return Task.CompletedTask;
    }
}