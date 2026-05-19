using CustomerOrderSystem.Application.DTOs.Customers;
using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Application.Interfaces.Services;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new Exception("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new Exception("Customer email is required.");
        }

        Customer customer = new Customer
        {
            FullName = request.FullName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        Customer createdCustomer = await _customerRepository.AddAsync(customer);

        return new CustomerResponse
        {
            Id = createdCustomer.Id,
            FullName = createdCustomer.FullName,
            Email = createdCustomer.Email,
            PhoneNumber = createdCustomer.PhoneNumber
        };
    }

    public async Task<List<CustomerResponse>> GetAllAsync()
    {
        List<Customer> customers = await _customerRepository.GetAllAsync();

        return customers.Select(customer => new CustomerResponse
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        }).ToList();
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        Customer? customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        return new CustomerResponse
        {
            Id = customer.Id,
            FullName = customer.FullName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber
        };
    }
}