using MySqlConnector;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Repositories;

public class PickupPointRepository : RepositoryBase<PickupPoint>
{
    public PickupPointRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "PickupPoints";
    protected override string IdColumn => "p.Id";
    protected override string OrderBySql => "p.Code";
    protected override string SelectSql => "SELECT p.Id, p.Code, p.City, p.Address, p.WorkingHours, p.Phone FROM PickupPoints p";
    protected override string InsertSql => "INSERT INTO PickupPoints (Code, City, Address, WorkingHours, Phone) VALUES (@code, @city, @address, @hours, @phone)";
    protected override string UpdateSql => "UPDATE PickupPoints SET Code=@code, City=@city, Address=@address, WorkingHours=@hours, Phone=@phone WHERE Id=@id";
    protected override int IdOf(PickupPoint e) => e.Id;
    protected override PickupPoint Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Code = r.GetString(1), City = r.GetString(2),
        Address = r.GetString(3), WorkingHours = r.GetString(4), Phone = r.GetString(5)
    };
    protected override void Bind(MySqlCommand cmd, PickupPoint e)
    {
        cmd.Parameters.AddWithValue("@code", e.Code);
        cmd.Parameters.AddWithValue("@city", e.City);
        cmd.Parameters.AddWithValue("@address", e.Address);
        cmd.Parameters.AddWithValue("@hours", e.WorkingHours);
        cmd.Parameters.AddWithValue("@phone", e.Phone);
    }
}

public class EmployeeRepository : RepositoryBase<Employee>
{
    public EmployeeRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "Employees";
    protected override string IdColumn => "e.Id";
    protected override string OrderBySql => "e.FullName";
    protected override string SelectSql =>
        "SELECT e.Id, e.FullName, e.Position, e.Phone, e.PickupPointId, p.Code " +
        "FROM Employees e JOIN PickupPoints p ON p.Id = e.PickupPointId";
    protected override string InsertSql => "INSERT INTO Employees (FullName, `Position`, Phone, PickupPointId) VALUES (@name, @position, @phone, @point)";
    protected override string UpdateSql => "UPDATE Employees SET FullName=@name, `Position`=@position, Phone=@phone, PickupPointId=@point WHERE Id=@id";
    protected override int IdOf(Employee e) => e.Id;
    protected override Employee Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), FullName = r.GetString(1), Position = r.GetString(2),
        Phone = r.GetString(3), PickupPointId = r.GetInt32(4), PickupPointCode = r.GetString(5)
    };
    protected override void Bind(MySqlCommand cmd, Employee e)
    {
        cmd.Parameters.AddWithValue("@name", e.FullName);
        cmd.Parameters.AddWithValue("@position", e.Position);
        cmd.Parameters.AddWithValue("@phone", e.Phone);
        cmd.Parameters.AddWithValue("@point", e.PickupPointId);
    }
}

public class CustomerRepository : RepositoryBase<Customer>
{
    public CustomerRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "Customers";
    protected override string IdColumn => "c.Id";
    protected override string OrderBySql => "c.FullName";
    protected override string SelectSql => "SELECT c.Id, c.FullName, c.Phone, c.Email FROM Customers c";
    protected override string InsertSql => "INSERT INTO Customers (FullName, Phone, Email) VALUES (@name, @phone, @email)";
    protected override string UpdateSql => "UPDATE Customers SET FullName=@name, Phone=@phone, Email=@email WHERE Id=@id";
    protected override int IdOf(Customer e) => e.Id;
    protected override Customer Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), FullName = r.GetString(1), Phone = r.GetString(2), Email = r.GetString(3)
    };
    protected override void Bind(MySqlCommand cmd, Customer e)
    {
        cmd.Parameters.AddWithValue("@name", e.FullName);
        cmd.Parameters.AddWithValue("@phone", e.Phone);
        cmd.Parameters.AddWithValue("@email", e.Email);
    }
}

public class ProductRepository : RepositoryBase<Product>
{
    public ProductRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "Products";
    protected override string IdColumn => "p.Id";
    protected override string OrderBySql => "p.Name";
    protected override string SelectSql => "SELECT p.Id, p.Name, p.Sku, p.Price FROM Products p";
    protected override string InsertSql => "INSERT INTO Products (Name, Sku, Price) VALUES (@name, @sku, @price)";
    protected override string UpdateSql => "UPDATE Products SET Name=@name, Sku=@sku, Price=@price WHERE Id=@id";
    protected override int IdOf(Product e) => e.Id;
    protected override Product Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Name = r.GetString(1), Sku = r.GetString(2), Price = r.GetDecimal(3)
    };
    protected override void Bind(MySqlCommand cmd, Product e)
    {
        cmd.Parameters.AddWithValue("@name", e.Name);
        cmd.Parameters.AddWithValue("@sku", e.Sku);
        cmd.Parameters.AddWithValue("@price", e.Price);
    }
}

public class OrderItemRepository : RepositoryBase<OrderItem>
{
    public OrderItemRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "OrderItems";
    protected override string IdColumn => "i.Id";
    protected override string OrderBySql => "i.Id";
    protected override string SelectSql =>
        "SELECT i.Id, i.OrderId, i.ProductId, i.Quantity, i.UnitPrice, p.Name " +
        "FROM OrderItems i JOIN Products p ON p.Id = i.ProductId";
    protected override string InsertSql => "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (@order, @product, @qty, @price)";
    protected override string UpdateSql => "UPDATE OrderItems SET OrderId=@order, ProductId=@product, Quantity=@qty, UnitPrice=@price WHERE Id=@id";
    protected override int IdOf(OrderItem e) => e.Id;
    protected override OrderItem Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), OrderId = r.GetInt32(1), ProductId = r.GetInt32(2),
        Quantity = r.GetInt32(3), UnitPrice = r.GetDecimal(4), ProductName = r.GetString(5)
    };
    protected override void Bind(MySqlCommand cmd, OrderItem e)
    {
        cmd.Parameters.AddWithValue("@order", e.OrderId);
        cmd.Parameters.AddWithValue("@product", e.ProductId);
        cmd.Parameters.AddWithValue("@qty", e.Quantity);
        cmd.Parameters.AddWithValue("@price", e.UnitPrice);
    }

    public IReadOnlyList<OrderItem> GetByOrderId(int orderId)
        => Query<OrderItem>($"{SelectSql} WHERE i.OrderId = @order ORDER BY {OrderBySql}",
            c => c.Parameters.AddWithValue("@order", orderId), Map);
}

public class OrderRepository : RepositoryBase<Order>
{
    public OrderRepository(IDbConnectionFactory f) : base(f) { }
    protected override string TableName => "Orders";
    protected override string IdColumn => "o.Id";
    protected override string OrderBySql => "o.CreatedAt DESC, o.Id DESC";
    protected override string SelectSql =>
        "SELECT o.Id, o.OrderNumber, o.CustomerId, o.PickupPointId, o.CreatedAt, o.Status, " +
        "o.ArrivedAt, o.IssuedAt, o.IssuedByEmployeeId, c.FullName, p.Code, e.FullName, " +
        "IFNULL((SELECT SUM(i.Quantity * i.UnitPrice) FROM OrderItems i WHERE i.OrderId = o.Id), 0) " +
        "FROM Orders o JOIN Customers c ON c.Id = o.CustomerId " +
        "JOIN PickupPoints p ON p.Id = o.PickupPointId " +
        "LEFT JOIN Employees e ON e.Id = o.IssuedByEmployeeId";
    protected override string InsertSql =>
        "INSERT INTO Orders (OrderNumber, CustomerId, PickupPointId, CreatedAt, Status, ArrivedAt, IssuedAt, IssuedByEmployeeId) " +
        "VALUES (@num, @cust, @point, @created, @status, @arrived, @issued, @issuedBy)";
    protected override string UpdateSql =>
        "UPDATE Orders SET OrderNumber=@num, CustomerId=@cust, PickupPointId=@point, CreatedAt=@created, " +
        "Status=@status, ArrivedAt=@arrived, IssuedAt=@issued, IssuedByEmployeeId=@issuedBy WHERE Id=@id";
    protected override int IdOf(Order e) => e.Id;

    protected override Order Map(MySqlDataReader r) => new()
    {
        Id = r.GetInt32(0), OrderNumber = r.GetString(1), CustomerId = r.GetInt32(2),
        PickupPointId = r.GetInt32(3), CreatedAt = r.GetDateTime(4), Status = r.GetString(5),
        ArrivedAt = r.GetNullable<DateTime>(6), IssuedAt = r.GetNullable<DateTime>(7),
        IssuedByEmployeeId = r.GetNullable<int>(8), CustomerName = r.GetString(9),
        PickupPointCode = r.GetString(10), IssuedByName = r.GetNullableString(11),
        Total = r.GetDecimal(12)
    };

    protected override void Bind(MySqlCommand cmd, Order e)
    {
        cmd.Parameters.AddWithValue("@num", e.OrderNumber);
        cmd.Parameters.AddWithValue("@cust", e.CustomerId);
        cmd.Parameters.AddWithValue("@point", e.PickupPointId);
        cmd.Parameters.AddWithValue("@created", e.CreatedAt);
        cmd.Parameters.AddWithValue("@status", e.Status);
        cmd.Parameters.AddWithValue("@arrived", Db.Val(e.ArrivedAt));
        cmd.Parameters.AddWithValue("@issued", Db.Val(e.IssuedAt));
        cmd.Parameters.AddWithValue("@issuedBy", Db.Val(e.IssuedByEmployeeId));
    }

    /// <summary>Фильтр по статусу.</summary>
    public IReadOnlyList<Order> GetByStatus(string status)
        => Query<Order>($"{SelectSql} WHERE o.Status = @status ORDER BY {OrderBySql}",
            c => c.Parameters.AddWithValue("@status", status), Map);

    /// <summary>Поиск по номеру заказа или ФИО клиента.</summary>
    public IReadOnlyList<Order> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return GetAll();
        return Query<Order>(
            $"{SelectSql} WHERE o.OrderNumber LIKE @q OR c.FullName LIKE @q ORDER BY {OrderBySql}",
            c => c.Parameters.AddWithValue("@q", "%" + query.Trim() + "%"), Map);
    }

    /// <summary>Позиции заказа с наименованием товара.</summary>
    public IReadOnlyList<OrderItem> GetOrderDetails(int orderId)
        => new OrderItemRepository(Factory).GetByOrderId(orderId);
}

/// <summary>Отчёт: количество выданных заказов по каждому ПВЗ за период (GROUP BY).</summary>
public class ReportRepository
{
    private readonly IDbConnectionFactory _factory;

    public ReportRepository(IDbConnectionFactory factory)
        => _factory = factory ?? throw new ArgumentNullException(nameof(factory));

    public IReadOnlyList<IssuedReportRow> GetIssuedByPoint(DateTime from, DateTime to)
    {
        if (to.Date < from.Date)
            throw new ArgumentException("Дата окончания периода раньше даты начала.");

        const string sql =
            "SELECT p.Code, p.City, p.Address, COUNT(o.Id) AS IssuedCount " +
            "FROM PickupPoints p LEFT JOIN Orders o ON o.PickupPointId = p.Id " +
            "AND o.Status = @status AND o.IssuedAt >= @from AND o.IssuedAt < @to " +
            "GROUP BY p.Id, p.Code, p.City, p.Address ORDER BY p.Code";

        return Db.Query(_factory, sql, c =>
        {
            c.Parameters.AddWithValue("@status", Services.OrderService.StatusIssued);
            c.Parameters.AddWithValue("@from", from.Date);
            c.Parameters.AddWithValue("@to", to.Date.AddDays(1));
        }, r => new IssuedReportRow
        {
            Code = r.GetString(0), City = r.GetString(1), Address = r.GetString(2), IssuedCount = Convert.ToInt32(r.GetValue(3))
        });
    }
}
