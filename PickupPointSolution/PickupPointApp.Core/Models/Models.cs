namespace PickupPointApp.Core.Models;

public class PickupPoint
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public string WorkingHours { get; set; } = "";
    public string Phone { get; set; } = "";
    public override string ToString() => $"{Code} — {City}, {Address}";
}

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public string Phone { get; set; } = "";
    public int PickupPointId { get; set; }
    /// <summary>Код ПВЗ (только для отображения, заполняется JOIN-ом).</summary>
    public string? PickupPointCode { get; set; }
    public override string ToString() => FullName;
}

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public override string ToString() => FullName;
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal Price { get; set; }
    public override string ToString() => $"{Sku} — {Name}";
}

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public int CustomerId { get; set; }
    public int PickupPointId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Новый";
    public DateTime? ArrivedAt { get; set; }
    public DateTime? IssuedAt { get; set; }
    public int? IssuedByEmployeeId { get; set; }

    // Поля только для отображения (заполняются JOIN-ами)
    public string? CustomerName { get; set; }
    public string? PickupPointCode { get; set; }
    public string? IssuedByName { get; set; }
    public decimal Total { get; set; }
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? ProductName { get; set; }
    public decimal Sum => Quantity * UnitPrice;
}

public class IssuedReportRow
{
    public string Code { get; set; } = "";
    public string City { get; set; } = "";
    public string Address { get; set; } = "";
    public int IssuedCount { get; set; }
}
