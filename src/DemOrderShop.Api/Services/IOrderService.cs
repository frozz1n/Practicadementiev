using DemOrderShop.Models;

namespace DemOrderShop.Api.Services;

public interface IOrderService
{
    Task<IReadOnlyList<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(Guid id);
    Task<Order> CreateAsync(Order order);
    Task<Order> UpdateAsync(Order order);
    Task<Order> ChangeStatusAsync(Guid id, OrderStatus status);
    Task DeleteAsync(Guid id);
}
