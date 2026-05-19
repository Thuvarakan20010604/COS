using CustomerOrderSystem.Application.DTOs.Orders;
using CustomerOrderSystem.Application.Interfaces.Repositories;
using CustomerOrderSystem.Application.Interfaces.Services;
using CustomerOrderSystem.Domain.Entities;

namespace CustomerOrderSystem.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request)
    {
        Customer? customer = await _customerRepository.GetByIdAsync(request.CustomerId);

        if (customer == null)
        {
            throw new Exception("Customer not found.");
        }

        if (request.Items == null || request.Items.Count == 0)
        {
            throw new Exception("Order must contain at least one product.");
        }

        Order order = new Order
        {
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            OrderDate = DateTime.Now,
            Status = "Confirmed"
        };

        decimal totalAmount = 0;

        foreach (CreateOrderItemRequest itemRequest in request.Items)
        {
            if (itemRequest.Quantity <= 0)
            {
                throw new Exception("Product quantity must be greater than zero.");
            }

            Product? product = await _productRepository.GetByIdAsync(itemRequest.ProductId);

            if (product == null)
            {
                throw new Exception($"Product with ID {itemRequest.ProductId} not found.");
            }

            if (product.StockQuantity < itemRequest.Quantity)
            {
                throw new Exception($"Not enough stock for product: {product.Name}");
            }

            decimal lineTotal = product.Price * itemRequest.Quantity;

            OrderItem orderItem = new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = itemRequest.Quantity,
                LineTotal = lineTotal
            };

            order.Items.Add(orderItem);

            totalAmount += lineTotal;

            product.StockQuantity -= itemRequest.Quantity;

            await _productRepository.UpdateAsync(product);
        }

        order.TotalAmount = totalAmount;

        Order createdOrder = await _orderRepository.AddAsync(order);

        return MapToResponse(createdOrder);
    }

    public async Task<List<OrderResponse>> GetAllAsync()
    {
        List<Order> orders = await _orderRepository.GetAllAsync();

        return orders.Select(order => MapToResponse(order)).ToList();
    }

    public async Task<OrderResponse?> GetByIdAsync(int id)
    {
        Order? order = await _orderRepository.GetByIdAsync(id);

        if (order == null)
        {
            return null;
        }

        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            CustomerName = order.CustomerName,
            OrderDate = order.OrderDate,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                LineTotal = item.LineTotal
            }).ToList()
        };
    }
}