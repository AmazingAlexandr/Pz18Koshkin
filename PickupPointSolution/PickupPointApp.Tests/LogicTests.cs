using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;
using Xunit;

namespace PickupPointApp.Tests;

public class OrderServiceTests
{
    [Theory]
    [InlineData("Новый", true)]
    [InlineData("В пути", true)]
    [InlineData("В ПВЗ", true)]
    [InlineData("Выдан", true)]
    [InlineData("Возврат", true)]
    [InlineData("Неизвестно", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValidStatus_Returns_Expected(string? status, bool expected)
        => Assert.Equal(expected, new OrderService().IsValidStatus(status));

    [Fact]
    public void CalculateTotal_Sums_Items()
    {
        var items = new[]
        {
            new OrderItem { Quantity = 2, UnitPrice = 10.50m },
            new OrderItem { Quantity = 1, UnitPrice = 4m }
        };
        Assert.Equal(25m, new OrderService().CalculateTotal(items));
        Assert.Equal(0m, new OrderService().CalculateTotal(Array.Empty<OrderItem>()));
    }
}

public class ModelTests
{
    [Fact]
    public void ToString_Overrides_Are_Used_In_ComboBoxes()
    {
        Assert.Equal("MSK — Москва, ул. 1", new PickupPoint { Code = "MSK", City = "Москва", Address = "ул. 1" }.ToString());
        Assert.Equal("Анна", new Employee { FullName = "Анна" }.ToString());
        Assert.Equal("Иван", new Customer { FullName = "Иван" }.ToString());
        Assert.Equal("S-1 — Чайник", new Product { Sku = "S-1", Name = "Чайник" }.ToString());
    }

    [Fact]
    public void Defaults_Are_Sane()
    {
        var o = new Order();
        Assert.Equal("Новый", o.Status);
        Assert.Null(o.IssuedAt);
        Assert.Equal(6m, new OrderItem { Quantity = 3, UnitPrice = 2m }.Sum);
        Assert.Equal(0, new IssuedReportRow().IssuedCount);
    }
}

public class ValidatorTests
{
    [Theory]
    [InlineData("+79990001122", true)]
    [InlineData("8 (999) 000-11-22", true)]
    [InlineData("12345", false)]
    [InlineData("abc", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Phone(string? phone, bool expected) => Assert.Equal(expected, EntityValidator.IsValidPhone(phone));

    [Theory]
    [InlineData("a@b.ru", true)]
    [InlineData("  a@b.ru ", true)]
    [InlineData("a@b", false)]
    [InlineData("a b@c.ru", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Email(string? email, bool expected) => Assert.Equal(expected, EntityValidator.IsValidEmail(email));

    [Fact]
    public void Customer_Valid_And_Invalid()
    {
        Assert.Empty(EntityValidator.ValidateCustomer(new Customer { FullName = "А Б", Phone = "+79990001122", Email = "a@b.ru" }));
        Assert.Equal(3, EntityValidator.ValidateCustomer(new Customer()).Count);
    }

    [Theory]
    [InlineData(100, 0)]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    public void Product_Price(decimal price, int errors)
        => Assert.Equal(errors, EntityValidator.ValidateProduct(new Product { Name = "x", Sku = "y", Price = price }).Count);

    [Fact]
    public void Product_Empty_Fields()
        => Assert.Equal(3, EntityValidator.ValidateProduct(new Product()).Count);

    [Fact]
    public void Employee_Valid_And_Invalid()
    {
        Assert.Empty(EntityValidator.ValidateEmployee(new Employee { FullName = "А", Position = "О", Phone = "+79990001122", PickupPointId = 1 }));
        Assert.Equal(4, EntityValidator.ValidateEmployee(new Employee()).Count);
    }

    [Fact]
    public void PickupPoint_Valid_And_Invalid()
    {
        Assert.Empty(EntityValidator.ValidatePickupPoint(new PickupPoint
        { Code = "M", City = "М", Address = "А", WorkingHours = "9-21", Phone = "+74950000000" }));
        Assert.Equal(5, EntityValidator.ValidatePickupPoint(new PickupPoint()).Count);
    }

    private static Order ValidOrder() => new()
    {
        OrderNumber = "ORD-1", CustomerId = 1, PickupPointId = 1, Status = "Новый",
        CreatedAt = new DateTime(2026, 11, 1)
    };

    [Fact]
    public void Order_Valid() => Assert.Empty(EntityValidator.ValidateOrder(ValidOrder()));

    [Fact]
    public void Order_Empty_Fields_And_Bad_Status()
    {
        var o = new Order { Status = "Неизвестно" };
        Assert.Equal(4, EntityValidator.ValidateOrder(o).Count);
    }

    [Fact]
    public void Order_Dates_Before_Creation_Are_Invalid()
    {
        var o = ValidOrder();
        o.ArrivedAt = o.CreatedAt.AddDays(-1);
        o.IssuedAt = o.CreatedAt.AddDays(-1);
        Assert.Equal(2, EntityValidator.ValidateOrder(o).Count);
    }

    [Fact]
    public void Order_Issued_Requires_Date_And_Employee()
    {
        var o = ValidOrder();
        o.Status = "Выдан";
        Assert.Single(EntityValidator.ValidateOrder(o));
        o.IssuedAt = o.CreatedAt.AddDays(2);
        Assert.Single(EntityValidator.ValidateOrder(o));
        o.IssuedByEmployeeId = 1;
        Assert.Empty(EntityValidator.ValidateOrder(o));
    }

    [Fact]
    public void OrderItem_Valid_And_Invalid()
    {
        Assert.Empty(EntityValidator.ValidateOrderItem(new OrderItem { OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1m }));
        Assert.Equal(4, EntityValidator.ValidateOrderItem(new OrderItem()).Count);
    }
}
