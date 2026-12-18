using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class OrderItemsWindow : Window
{
    private readonly Order _order;

    public OrderItemsWindow() { _order = new Order(); InitializeComponent(); }

    public OrderItemsWindow(Order order) : this()
    {
        _order = order;
        HeaderText.Text = $"Заказ {order.OrderNumber} — {order.CustomerName}";
        try
        {
            ProductBox.ItemsSource = AppServices.Products.GetAll();
            Reload();
        }
        catch (DataAccessException ex)
        {
            FormHelper.ShowErrors(ErrorText, new[] { ex.Message });
        }
    }

    private void Reload()
    {
        var items = AppServices.Orders.GetOrderDetails(_order.Id);
        ItemsGrid.ItemsSource = items.ToList();
        TotalText.Text = $"Итого: {AppServices.OrderService.CalculateTotal(items):N2} ₽";
    }

    private void ItemsGrid_AutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        switch (e.PropertyName)
        {
            case "Id" or "OrderId" or "ProductId": e.Cancel = true; break;
            case "ProductName": e.Column.Header = "Товар"; break;
            case "Quantity": e.Column.Header = "Кол-во"; break;
            case "UnitPrice": e.Column.Header = "Цена за ед."; break;
            case "Sum": e.Column.Header = "Сумма"; break;
        }
    }

    private void AddItem_Click(object? sender, RoutedEventArgs e)
    {
        var product = ProductBox.SelectedItem as Product;
        var item = new OrderItem
        {
            OrderId = _order.Id,
            ProductId = product?.Id ?? 0,
            Quantity = int.TryParse(QtyBox.Text, out var q) ? q : 0,
            UnitPrice = product?.Price ?? 0   // цена фиксируется на момент добавления
        };
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidateOrderItem(item))) return;
        try
        {
            AppServices.OrderItems.Add(item);
            Reload();
        }
        catch (DataAccessException ex)
        {
            FormHelper.ShowErrors(ErrorText, new[] { ex.Message });
        }
    }

    private void DeleteItem_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is not OrderItem item)
        {
            FormHelper.ShowErrors(ErrorText, new[] { "Выберите позицию в таблице." });
            return;
        }
        try
        {
            AppServices.OrderItems.Delete(item.Id);
            Reload();
        }
        catch (DataAccessException ex)
        {
            FormHelper.ShowErrors(ErrorText, new[] { ex.Message });
        }
    }
}
