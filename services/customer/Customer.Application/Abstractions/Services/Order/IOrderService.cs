namespace Customer.Application.Abstractions.Services.Order;

public interface IOrderService
{
    Task<string> GetOrderNameByIdAsync(Guid orderId);
}