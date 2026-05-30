# DemOrderShop — система учёта заказов интернет-магазина

**Студент:** Дементьев Григорий Иванович  
**Группа:** ДКИП-304ПРОГ  
**Учебная практика:** вариант 6 — система учёта заказов интернет-магазина

## Возможности

- добавление, просмотр, редактирование и удаление заказов;
- смена статуса заказа;
- хранение данных в `orders.json`;
- REST API (ASP.NET Core);
- веб-интерфейс (HTML + JavaScript fetch).

## Стек

- C# / .NET 9
- ASP.NET Core Web API
- System.Text.Json
- HTML, CSS, JavaScript

## Структура

```
DemOrderShop/
  src/
    DemOrderShop.Models/      — класс Order, enum OrderStatus
    DemOrderShop.ConsoleTest/ — тест этапа 1 (консоль)
    DemOrderShop.Api/         — API, репозиторий, сервис, wwwroot
      Data/orders.json
      wwwroot/index.html
```

## Запуск

### 1. Тест этапа 1 (консоль)

```powershell
cd C:\Users\724\DemOrderShop\src\DemOrderShop.ConsoleTest
dotnet run
```

### 2. API + веб-интерфейс

```powershell
cd C:\Users\724\DemOrderShop\src\DemOrderShop.Api
dotnet run --launch-profile https
```

- Swagger: https://localhost:5001/swagger (или http://localhost:5000/swagger)
- Веб-интерфейс: https://localhost:5001/ (или http://localhost:5000/)

## API

| Метод | URL | Описание |
|-------|-----|----------|
| GET | `/api/orders` | все заказы |
| GET | `/api/orders/{id}` | заказ по ID |
| POST | `/api/orders` | создать заказ |
| PUT | `/api/orders/{id}` | обновить заказ |
| PUT | `/api/orders/{id}/status` | сменить статус |
| DELETE | `/api/orders/{id}` | удалить заказ |
