using System.Text.RegularExpressions;
using PickupPointApp.Core.Models;

namespace PickupPointApp.Core.Services;

public class OrderService
{
    public const string StatusIssued = "Выдан";

    public static readonly IReadOnlyList<string> Statuses =
        new[] { "Новый", "В пути", "В ПВЗ", StatusIssued, "Возврат" };

    public bool IsValidStatus(string? status) => status != null && Statuses.Contains(status);

    public decimal CalculateTotal(IEnumerable<OrderItem> items) => items.Sum(i => i.Quantity * i.UnitPrice);
}

/// <summary>Валидаторы сущностей. Возвращают список сообщений об ошибках (пустой — всё корректно).</summary>
public static class EntityValidator
{
    private static readonly Regex PhoneRx = new(@"^\+?\d{10,15}$");
    private static readonly Regex EmailRx = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public static bool IsValidPhone(string? phone)
        => !string.IsNullOrWhiteSpace(phone) && PhoneRx.IsMatch(Regex.Replace(phone, @"[\s\-\(\)]", ""));

    public static bool IsValidEmail(string? email)
        => !string.IsNullOrWhiteSpace(email) && EmailRx.IsMatch(email.Trim());

    private static void Required(List<string> errors, string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) errors.Add($"Поле «{field}» обязательно для заполнения.");
    }

    private static void Phone(List<string> errors, string? phone)
    {
        if (!IsValidPhone(phone)) errors.Add("Телефон должен содержать 10–15 цифр (например, +79990001122).");
    }

    public static List<string> ValidateCustomer(Customer c)
    {
        var e = new List<string>();
        Required(e, c.FullName, "ФИО");
        Phone(e, c.Phone);
        if (!IsValidEmail(c.Email)) e.Add("Некорректный email.");
        return e;
    }

    public static List<string> ValidateProduct(Product p)
    {
        var e = new List<string>();
        Required(e, p.Name, "Наименование");
        Required(e, p.Sku, "Артикул");
        if (p.Price <= 0) e.Add("Цена должна быть больше нуля.");
        return e;
    }

    public static List<string> ValidateEmployee(Employee emp)
    {
        var e = new List<string>();
        Required(e, emp.FullName, "ФИО");
        Required(e, emp.Position, "Должность");
        Phone(e, emp.Phone);
        if (emp.PickupPointId <= 0) e.Add("Выберите ПВЗ.");
        return e;
    }

    public static List<string> ValidatePickupPoint(PickupPoint p)
    {
        var e = new List<string>();
        Required(e, p.Code, "Код");
        Required(e, p.City, "Город");
        Required(e, p.Address, "Адрес");
        Required(e, p.WorkingHours, "Режим работы");
        Phone(e, p.Phone);
        return e;
    }

    public static List<string> ValidateOrder(Order o)
    {
        var e = new List<string>();
        Required(e, o.OrderNumber, "Номер заказа");
        if (o.CustomerId <= 0) e.Add("Выберите клиента.");
        if (o.PickupPointId <= 0) e.Add("Выберите ПВЗ.");
        if (!OrderService.Statuses.Contains(o.Status)) e.Add("Недопустимый статус заказа.");
        if (o.ArrivedAt < o.CreatedAt) e.Add("Дата поступления раньше даты оформления.");
        if (o.IssuedAt < o.CreatedAt) e.Add("Дата выдачи раньше даты оформления.");
        if (o.Status == OrderService.StatusIssued && (o.IssuedAt == null || o.IssuedByEmployeeId == null))
            e.Add("Для статуса «Выдан» укажите дату выдачи и сотрудника.");
        return e;
    }

    public static List<string> ValidateOrderItem(OrderItem i)
    {
        var e = new List<string>();
        if (i.OrderId <= 0) e.Add("Не указан заказ.");
        if (i.ProductId <= 0) e.Add("Выберите товар.");
        if (i.Quantity <= 0) e.Add("Количество должно быть больше нуля.");
        if (i.UnitPrice <= 0) e.Add("Цена должна быть больше нуля.");
        return e;
    }
}
