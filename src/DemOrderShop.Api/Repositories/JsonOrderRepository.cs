using System.Text.Json;
using DemOrderShop.Models;

namespace DemOrderShop.Api.Repositories;

public class JsonOrderRepository : IOrderRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public JsonOrderRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "orders.json");

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync()
    {
        var orders = await ReadAllAsync();
        return orders.OrderByDescending(o => o.CreatedAt).ToList();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        var orders = await ReadAllAsync();
        return orders.FirstOrDefault(o => o.Id == id);
    }

    public async Task AddAsync(Order order)
    {
        var orders = (await ReadAllAsync()).ToList();
        orders.Add(order);
        await WriteAllAsync(orders);
    }

    public async Task UpdateAsync(Order order)
    {
        var orders = (await ReadAllAsync()).ToList();
        var index = orders.FindIndex(o => o.Id == order.Id);
        if (index < 0)
        {
            throw new KeyNotFoundException($"Заказ с id {order.Id} не найден.");
        }

        orders[index] = order;
        await WriteAllAsync(orders);
    }

    public async Task DeleteAsync(Guid id)
    {
        var orders = (await ReadAllAsync()).ToList();
        if (orders.RemoveAll(o => o.Id == id) == 0)
        {
            throw new KeyNotFoundException($"Заказ с id {id} не найден.");
        }

        await WriteAllAsync(orders);
    }

    private async Task<List<Order>> ReadAllAsync()
    {
        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return [];
            }

            var records = JsonSerializer.Deserialize<List<OrderRecord>>(json, _jsonOptions) ?? [];
            return records.Select(r => r.ToOrder()).ToList();
        }
        catch (JsonException)
        {
            await File.WriteAllTextAsync(_filePath, "[]");
            return [];
        }
    }

    private async Task WriteAllAsync(List<Order> orders)
    {
        var records = orders.Select(OrderRecord.FromOrder).ToList();
        var json = JsonSerializer.Serialize(records, _jsonOptions);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private sealed class OrderRecord
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string ItemsDescription { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } = nameof(OrderStatus.New);

        public static OrderRecord FromOrder(Order order) => new()
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            ItemsDescription = order.ItemsDescription,
            TotalAmount = order.TotalAmount,
            DeliveryAddress = order.DeliveryAddress,
            CreatedAt = order.CreatedAt,
            Status = order.Status.ToString()
        };

        public Order ToOrder()
        {
            var order = new Order
            {
                Id = Id,
                CustomerName = CustomerName,
                CustomerPhone = CustomerPhone,
                ItemsDescription = ItemsDescription,
                TotalAmount = TotalAmount,
                DeliveryAddress = DeliveryAddress,
                CreatedAt = CreatedAt
            };

            if (Enum.TryParse<OrderStatus>(Status, ignoreCase: true, out var status))
            {
                order.ChangeStatus(status);
            }

            return order;
        }
    }
}
