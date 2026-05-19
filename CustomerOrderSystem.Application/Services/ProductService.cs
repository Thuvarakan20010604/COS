using CustomerOrderSystem.Application.DTOs.Products;
using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Application.Interfaces.Services;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new Exception("Product name is required.");
        }

        if (request.Price <= 0)
        {
            throw new Exception("Product price must be greater than zero.");
        }

        if (request.StockQuantity < 0)
        {
            throw new Exception("Stock quantity cannot be negative.");
        }

        Product product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        Product createdProduct = await _productRepository.AddAsync(product);

        return new ProductResponse
        {
            Id = createdProduct.Id,
            Name = createdProduct.Name,
            Price = createdProduct.Price,
            StockQuantity = createdProduct.StockQuantity
        };
    }

    public async Task<List<ProductResponse>> GetAllAsync()
    {
        List<Product> products = await _productRepository.GetAllAsync();

        return products.Select(product => new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        }).ToList();
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        Product? product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            return null;
        }

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }
}