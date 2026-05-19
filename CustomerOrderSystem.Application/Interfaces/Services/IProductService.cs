using CustomerOrderSystem.Application.DTOs.Products;

namespace CustomerOrderSystem.Application.Interfaces.Services;

public interface IProductService
{
    Task<ProductResponse> CreateAsync(CreateProductRequest request);

    Task<List<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(int id);
}