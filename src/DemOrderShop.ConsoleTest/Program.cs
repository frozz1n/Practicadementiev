using DemOrderShop.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Тест создания заказов (Этап 1) ===\n");

var order1 = new Order
{
    CustomerName = "Иванов Иван",
    CustomerPhone = "+7 900 111-22-33",
    ItemsDescription = "Кроссовки x1, Носки x2",
    TotalAmount = 4590,
    DeliveryAddress = "г. Москва, ул. Ленина, 10"
};

var order2 = new Order
{
    CustomerName = "Петрова Анна",
    CustomerPhone = "+7 900 444-55-66",
    ItemsDescription = "Наушники Bluetooth x1",
    TotalAmount = 2990,
    DeliveryAddress = "г. Казань, пр. Победы, 5"
};

order1.ChangeStatus(OrderStatus.Confirmed);
order2.ChangeStatus(OrderStatus.Packed);

var orders = new List<Order> { order1, order2 };

foreach (var order in orders)
{
    Console.WriteLine($"Заказ: {order.CustomerName}");
    Console.WriteLine($"  Телефон: {order.CustomerPhone}");
    Console.WriteLine($"  Товары: {order.ItemsDescription}");
    Console.WriteLine($"  Сумма: {order.TotalAmount:C}");
    Console.WriteLine($"  Адрес: {order.DeliveryAddress}");
    Console.WriteLine($"  Статус: {order.Status}");
    Console.WriteLine($"  Id: {order.Id}");
    Console.WriteLine();
}

Console.WriteLine("Тест завершён успешно. Нажмите Enter для выхода...");
Console.ReadLine();
