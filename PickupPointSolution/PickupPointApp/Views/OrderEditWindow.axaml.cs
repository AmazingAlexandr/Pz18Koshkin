using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class OrderEditWindow : Window, IEditDialog<Order>
{
    private readonly int _id;
    public Order Result { get; private set; } = new();

    public OrderEditWindow() => InitializeComponent();

    public OrderEditWindow(Order? order) : this()
    {
        Title = order is null ? "Новый заказ" : "Редактирование заказа";

        // ComboBox заполняются из БД
        var customers = AppServices.Customers.GetAll();
        var points = AppServices.PickupPoints.GetAll();
        var employees = AppServices.Employees.GetAll().ToList();
        employees.Insert(0, new Employee { Id = 0, FullName = "— не указан —" });

        CustomerBox.ItemsSource = customers;
        PointBox.ItemsSource = points;
        StatusBox.ItemsSource = OrderService.Statuses;
        IssuedByBox.ItemsSource = employees;
        IssuedByBox.SelectedIndex = 0;

        if (order is null)
        {
            StatusBox.SelectedItem = "Новый";
            CreatedPicker.SelectedDate = DateTime.Today;
            return;
        }

        _id = order.Id;
        NumberBox.Text = order.OrderNumber;
        CustomerBox.SelectedItem = customers.FirstOrDefault(c => c.Id == order.CustomerId);
        PointBox.SelectedItem = points.FirstOrDefault(p => p.Id == order.PickupPointId);
        StatusBox.SelectedItem = order.Status;
        CreatedPicker.SelectedDate = order.CreatedAt.Date;
        ArrivedPicker.SelectedDate = order.ArrivedAt?.Date;
        IssuedPicker.SelectedDate = order.IssuedAt?.Date;
        IssuedByBox.SelectedItem = employees.FirstOrDefault(x => x.Id == order.IssuedByEmployeeId) ?? employees[0];
    }

    private void ClearArrived_Click(object? sender, RoutedEventArgs e) => ArrivedPicker.SelectedDate = null;
    private void ClearIssued_Click(object? sender, RoutedEventArgs e) => IssuedPicker.SelectedDate = null;

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        var issuedBy = (IssuedByBox.SelectedItem as Employee)?.Id ?? 0;
        var order = new Order
        {
            Id = _id,
            OrderNumber = NumberBox.Text?.Trim() ?? "",
            CustomerId = (CustomerBox.SelectedItem as Customer)?.Id ?? 0,
            PickupPointId = (PointBox.SelectedItem as PickupPoint)?.Id ?? 0,
            Status = StatusBox.SelectedItem as string ?? "",
            CreatedAt = CreatedPicker.SelectedDate ?? default,
            ArrivedAt = ArrivedPicker.SelectedDate,
            IssuedAt = IssuedPicker.SelectedDate,
            IssuedByEmployeeId = issuedBy > 0 ? issuedBy : null
        };
        if (CreatedPicker.SelectedDate is null)
        {
            FormHelper.ShowErrors(ErrorText, new[] { "Укажите дату оформления." });
            return;
        }
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidateOrder(order))) return;
        Result = order;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
