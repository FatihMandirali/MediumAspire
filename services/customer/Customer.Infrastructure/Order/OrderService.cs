using Customer.Application.Abstractions.Services.Order;

namespace Customer.Infrastructure.Order;

public sealed class OrderService(HttpClient client) : IOrderService
{

    public async Task<string> GetOrderNameByIdAsync(Guid orderId)
    {
        var response = await client.GetAsync($"/api/order");
        response.EnsureSuccessStatusCode();
        var orderName = await response.Content.ReadAsStringAsync();
        return orderName;
    }
}