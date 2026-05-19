using CustomerOrderSystem.Application.DTOs.Customers;
using CustomerOrderSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerOrderSystem.API.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerRequest request)
    {
        try
        {
            CustomerResponse customer = await _customerService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        List<CustomerResponse> customers = await _customerService.GetAllAsync();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        CustomerResponse? customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
        {
            return NotFound(new { message = "Customer not found." });
        }

        return Ok(customer);
    }
}