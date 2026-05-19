namespace CustomerOrderSystem.Application.DTOs.Orders;

public class CreateOrderRequest
{
    public int CustomerId{get;set;}
    public List<CreateOrderItemRequest> Items {get;set;} = new List<CreateOrderItemRequest>();
}
