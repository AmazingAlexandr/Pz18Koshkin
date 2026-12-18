using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Repositories;
using Xunit;

namespace PickupPointApp.Tests;

public class CustomerRepositoryTests : DbTestBase
{
    [Fact]
    public void Add_Then_GetById_Returns_Customer()
    {
        var repo = new CustomerRepository(Factory);
        int id = repo.Add(new Customer { FullName = "Иванов Иван Иванович", Phone = "+79990001122", Email = "ivanov@test.local" });

        var loaded = repo.GetById(id);

        Assert.NotNull(loaded);
        Assert.Equal("Иванов Иван Иванович", loaded!.FullName);
        Assert.Equal("ivanov@test.local", loaded.Email);
    }

    [Fact]
    public void GetAll_Update_Delete_Work()
    {
        var repo = new CustomerRepository(Factory);
        int id = NewCustomer();
        Assert.Single(repo.GetAll());

        repo.Update(new Customer { Id = id, FullName = "Новое Имя", Phone = "+79990009999", Email = "new@test.local" });
        Assert.Equal("Новое Имя", repo.GetById(id)!.FullName);

        repo.Delete(id);
        Assert.Null(repo.GetById(id));
        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void Add_Duplicate_Email_Throws_DataAccessException()
    {
        NewCustomer("dup@test.local");
        Assert.Throws<DataAccessException>(() => NewCustomer("dup@test.local", "Другой"));
    }
}

public class ProductRepositoryTests : DbTestBase
{
    [Fact]
    public void Crud_Works()
    {
        var repo = new ProductRepository(Factory);
        int id = NewProduct("A-1", 199.90m);
        Assert.Equal(199.90m, repo.GetById(id)!.Price);

        repo.Update(new Product { Id = id, Name = "Другой", Sku = "A-1", Price = 250m });
        Assert.Equal("Другой", repo.GetAll().Single().Name);

        repo.Delete(id);
        Assert.Null(repo.GetById(id));
    }

    [Fact]
    public void Add_NonPositive_Price_Violates_Check()
        => Assert.Throws<DataAccessException>(() => NewProduct("A-2", -5m));
}

public class PickupPointRepositoryTests : DbTestBase
{
    [Fact]
    public void Crud_Works()
    {
        var repo = new PickupPointRepository(Factory);
        int id = NewPoint("X-1");
        var p = repo.GetById(id)!;
        Assert.Equal("X-1", p.Code);

        p.City = "Казань";
        repo.Update(p);
        Assert.Equal("Казань", repo.GetAll().Single().City);

        repo.Delete(id);
        Assert.Null(repo.GetById(id));
    }

    [Fact]
    public void Delete_Point_With_Employee_Violates_ForeignKey()
    {
        int pointId = NewPoint();
        NewEmployee(pointId);
        Assert.Throws<DataAccessException>(() => new PickupPointRepository(Factory).Delete(pointId));
    }
}

public class EmployeeRepositoryTests : DbTestBase
{
    [Fact]
    public void Crud_Works_And_Join_Fills_PointCode()
    {
        var repo = new EmployeeRepository(Factory);
        int pointId = NewPoint("E-01");
        int id = NewEmployee(pointId);

        var e = repo.GetById(id)!;
        Assert.Equal("E-01", e.PickupPointCode);

        e.Position = "Заведующий";
        repo.Update(e);
        Assert.Equal("Заведующий", repo.GetAll().Single().Position);

        repo.Delete(id);
        Assert.Null(repo.GetById(id));
    }
}

public class OrderRepositoryTests : DbTestBase
{
    private (int customer, int point, int employee) Seed()
    {
        int point = NewPoint();
        return (NewCustomer(name: "Петров Пётр"), point, NewEmployee(point));
    }

    [Fact]
    public void Add_GetById_Update_Delete_With_Nullable_Dates()
    {
        var (customer, point, employee) = Seed();
        var repo = new OrderRepository(Factory);
        int id = NewOrder(customer, point, "T-0001");

        var o = repo.GetById(id)!;
        Assert.Null(o.ArrivedAt);
        Assert.Null(o.IssuedByName);
        Assert.Equal("Петров Пётр", o.CustomerName);

        o.Status = "Выдан";
        o.ArrivedAt = new DateTime(2026, 11, 3);
        o.IssuedAt = new DateTime(2026, 11, 5);
        o.IssuedByEmployeeId = employee;
        repo.Update(o);

        var updated = repo.GetById(id)!;
        Assert.Equal(new DateTime(2026, 11, 5), updated.IssuedAt);
        Assert.Equal("Сидоров Сидор", updated.IssuedByName);

        repo.Delete(id);
        Assert.Empty(repo.GetAll());
    }

    [Fact]
    public void GetByStatus_Filters()
    {
        var (customer, point, _) = Seed();
        NewOrder(customer, point, "T-1", "Новый");
        NewOrder(customer, point, "T-2", "В пути");

        var result = new OrderRepository(Factory).GetByStatus("В пути");

        Assert.Single(result);
        Assert.Equal("T-2", result[0].OrderNumber);
    }

    [Fact]
    public void Search_By_Number_Or_CustomerName_Or_Blank()
    {
        var (customer, point, _) = Seed();
        NewOrder(customer, point, "ORD-777");
        var repo = new OrderRepository(Factory);

        Assert.Single(repo.Search("777"));
        Assert.Single(repo.Search("Петров"));
        Assert.Empty(repo.Search("нет-такого"));
        Assert.Single(repo.Search("   "));   // пустой запрос = все заказы
    }

    [Fact]
    public void GetOrderDetails_Returns_Items_With_Product_Name_And_Total()
    {
        var (customer, point, _) = Seed();
        int orderId = NewOrder(customer, point);
        int p1 = NewProduct("S-1", 100m, "Чайник");
        int p2 = NewProduct("S-2", 50m, "Кружка");
        var items = new OrderItemRepository(Factory);
        items.Add(new OrderItem { OrderId = orderId, ProductId = p1, Quantity = 2, UnitPrice = 100m });
        items.Add(new OrderItem { OrderId = orderId, ProductId = p2, Quantity = 1, UnitPrice = 50m });

        var repo = new OrderRepository(Factory);
        var details = repo.GetOrderDetails(orderId);

        Assert.Equal(2, details.Count);
        Assert.Contains(details, d => d.ProductName == "Чайник");
        Assert.Equal(250m, repo.GetById(orderId)!.Total);
    }

    [Fact]
    public void Add_Issued_Without_Employee_Violates_Check()
    {
        var (customer, point, _) = Seed();
        Assert.Throws<DataAccessException>(() => NewOrder(customer, point, "T-9", "Выдан"));
    }

    [Fact]
    public void Add_Unknown_Status_Violates_Check()
    {
        var (customer, point, _) = Seed();
        Assert.Throws<DataAccessException>(() => NewOrder(customer, point, "T-8", "Неизвестно"));
    }
}

public class OrderItemRepositoryTests : DbTestBase
{
    [Fact]
    public void Crud_Works_And_Sum_Is_Computed()
    {
        int point = NewPoint();
        int orderId = NewOrder(NewCustomer(), point);
        int productId = NewProduct();
        var repo = new OrderItemRepository(Factory);

        int id = repo.Add(new OrderItem { OrderId = orderId, ProductId = productId, Quantity = 3, UnitPrice = 100m });
        var item = repo.GetById(id)!;
        Assert.Equal(300m, item.Sum);
        Assert.Single(repo.GetAll());

        item.Quantity = 5;
        repo.Update(item);
        Assert.Equal(5, repo.GetByOrderId(orderId).Single().Quantity);

        repo.Delete(id);
        Assert.Null(repo.GetById(id));
    }

    [Fact]
    public void Add_Same_Product_Twice_Violates_Unique()
    {
        int orderId = NewOrder(NewCustomer(), NewPoint());
        int productId = NewProduct();
        var repo = new OrderItemRepository(Factory);
        repo.Add(new OrderItem { OrderId = orderId, ProductId = productId, Quantity = 1, UnitPrice = 10m });

        Assert.Throws<DataAccessException>(() =>
            repo.Add(new OrderItem { OrderId = orderId, ProductId = productId, Quantity = 1, UnitPrice = 10m }));
    }

    [Fact]
    public void Add_Zero_Quantity_Violates_Check()
    {
        int orderId = NewOrder(NewCustomer(), NewPoint());
        int productId = NewProduct();
        Assert.Throws<DataAccessException>(() => new OrderItemRepository(Factory)
            .Add(new OrderItem { OrderId = orderId, ProductId = productId, Quantity = 0, UnitPrice = 10m }));
    }
}

public class ReportRepositoryTests : DbTestBase
{
    [Fact]
    public void GetIssuedByPoint_Counts_Only_Issued_In_Period()
    {
        int point = NewPoint("R-01");
        NewPoint("R-02");
        int customer = NewCustomer();
        int employee = NewEmployee(point);
        var orders = new OrderRepository(Factory);
        int id = NewOrder(customer, point, "R-1", "В ПВЗ");
        var o = orders.GetById(id)!;
        o.Status = "Выдан"; o.IssuedAt = new DateTime(2026, 11, 10, 15, 0, 0); o.IssuedByEmployeeId = employee;
        orders.Update(o);

        var report = new ReportRepository(Factory);
        var inPeriod = report.GetIssuedByPoint(new DateTime(2026, 11, 1), new DateTime(2026, 11, 10));
        var outside = report.GetIssuedByPoint(new DateTime(2026, 12, 1), new DateTime(2026, 12, 31));

        Assert.Equal(2, inPeriod.Count);
        Assert.Equal(1, inPeriod.Single(r => r.Code == "R-01").IssuedCount);
        Assert.Equal(0, inPeriod.Single(r => r.Code == "R-02").IssuedCount);
        Assert.All(outside, r => Assert.Equal(0, r.IssuedCount));
    }

    [Fact]
    public void GetIssuedByPoint_Reversed_Period_Throws()
        => Assert.Throws<ArgumentException>(() =>
            new ReportRepository(Factory).GetIssuedByPoint(new DateTime(2026, 12, 1), new DateTime(2026, 11, 1)));

    [Fact]
    public void Constructor_Null_Factory_Throws()
        => Assert.Throws<ArgumentNullException>(() => new ReportRepository(null!));
}

public class InfrastructureTests
{
    [Fact]
    public void Factory_Empty_ConnectionString_Throws()
        => Assert.Throws<ArgumentException>(() => new DbConnectionFactory("  "));

    [Fact]
    public void Repository_Null_Factory_Throws()
        => Assert.Throws<ArgumentNullException>(() => new CustomerRepository(null!));

    [Fact]
    public void Malformed_ConnectionString_Is_Wrapped_In_DataAccessException()
    {
        var repo = new CustomerRepository(new DbConnectionFactory("это не строка подключения"));
        var ex = Assert.Throws<DataAccessException>(() => repo.GetAll());
        Assert.NotNull(ex.InnerException);
    }

    [Fact]
    public void Unreachable_Server_Is_Wrapped_In_DataAccessException()
    {
        var cs = "Server=127.0.0.1;Port=1;Database=x;User Id=a;Password=b;Connection Timeout=1;";
        var repo = new CustomerRepository(new DbConnectionFactory(cs));
        Assert.Throws<DataAccessException>(() => repo.GetById(1));
        Assert.Throws<DataAccessException>(() => repo.Add(new Customer()));
        Assert.Throws<DataAccessException>(() => repo.Update(new Customer()));
        Assert.Throws<DataAccessException>(() => repo.Delete(1));
    }
}
