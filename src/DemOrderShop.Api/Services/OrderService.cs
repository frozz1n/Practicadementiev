using DemOrderShop.Api.Repositories;
using DemOrderShop.Models;

namespace DemOrderShop.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Order>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Order?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);

    public async Task<Order> CreateAsync(Order order)
    {
        ValidateOrder(order);
        order.Id = Guid.NewGuid();
        order.CreatedAt = DateTime.Now;
        order.ChangeStatus(OrderStatus.New);
        await _repository.AddAsync(order);
        return order;
    }

    public async Task<Order> UpdateAsync(Order order)
    {
        ValidateOrder(order);
        var existing = await _repository.GetByIdAsync(order.Id)
            ?? throw new KeyNotFoundException($"Заказ с id {order.Id} не найден.");

        order.ChangeStatus(existing.Status);
        await _repository.UpdateAsync(order);
        return order;
    }

    public async Task<Order> ChangeStatusAsync(Guid id, OrderStatus status)
    {
        var order = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Заказ с id {id} не найден.");

        order.ChangeStatus(status);
        await _repository.UpdateAsync(order);
        return order;
    }

    public Task DeleteAsync(Guid id) => _repository.DeleteAsync(id);

    private static void ValidateOrder(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.CustomerName))
        {
            throw new ArgumentException("Имя покупателя обязательно.");
        }

        if (string.IsNullOrWhiteSpace(order.ItemsDescription))
        {
            throw new ArgumentException("Описание товаров обязательно.");
        }

        if (order.TotalAmount <= 0)
        {
            throw new ArgumentException("Сумма заказа должна быть больше нуля.");
        }
    }
}
