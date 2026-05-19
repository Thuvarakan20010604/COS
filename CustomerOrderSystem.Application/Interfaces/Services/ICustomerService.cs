using CustomerOrderSystem.Application.DTOs.Customers;

namespace CustomerOrderSystem.Application.Interfaces.Services;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request);

    Task<List<CustomerResponse>> GetAllAsync();

    Task<CustomerResponse?> GetByIdAsync(int id);
}