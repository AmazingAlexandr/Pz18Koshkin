using MySqlConnector;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Repositories;
using Xunit;

// Тесты используют одну тестовую БД — параллельный запуск отключаем.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace PickupPointApp.Tests;

/// <summary>
/// Базовый класс интеграционных тестов: работает с БД PickupPointDB_Test (db/init_test.sql).
/// Строку подключения можно переопределить переменной окружения PVZ_TEST_CS.
/// Перед и после каждого теста таблицы очищаются.
/// </summary>
public abstract class DbTestBase : IDisposable
{
    protected static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("PVZ_TEST_CS")
        ?? "Server=localhost;Port=3306;Database=PickupPointDB_Test;User Id=pvz;Password=pvz_pass;CharSet=utf8mb4;Connection Timeout=5;";

    protected readonly IDbConnectionFactory Factory = new DbConnectionFactory(ConnectionString);

    protected DbTestBase() => Clean();
    public void Dispose() => Clean();

    private void Clean()
    {
        using var c = Factory.CreateConnection();
        using var cmd = new MySqlCommand(
            "DELETE FROM OrderItems; DELETE FROM Orders; DELETE FROM Employees; " +
            "DELETE FROM Customers; DELETE FROM Products; DELETE FROM PickupPoints;", c);
        cmd.ExecuteNonQuery();
    }

    protected int NewPoint(string code = "T-01") => new PickupPointRepository(Factory).Add(new PickupPoint
    { Code = code, City = "Москва", Address = "ул. Тестовая, 1", WorkingHours = "09:00–21:00", Phone = "+74950000000" });

    protected int NewCustomer(string email = "ivanov@test.local", string name = "Иванов Иван Иванович")
        => new CustomerRepository(Factory).Add(new Customer { FullName = name, Phone = "+79990001122", Email = email });

    protected int NewProduct(string sku = "T-SKU-1", decimal price = 100m, string name = "Тестовый товар")
        => new ProductRepository(Factory).Add(new Product { Name = name, Sku = sku, Price = price });

    protected int NewEmployee(int pointId, string name = "Сидоров Сидор")
        => new EmployeeRepository(Factory).Add(new Employee
        { FullName = name, Position = "Оператор", Phone = "+79991112233", PickupPointId = pointId });

    protected int NewOrder(int customerId, int pointId, string number = "T-0001", string status = "Новый")
        => new OrderRepository(Factory).Add(new Order
        {
            OrderNumber = number, CustomerId = customerId, PickupPointId = pointId,
            CreatedAt = new DateTime(2026, 11, 1), Status = status
        });
}
