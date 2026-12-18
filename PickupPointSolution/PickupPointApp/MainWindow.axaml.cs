using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class MainWindow : Window
{
    private enum Section { Orders, Customers, Products, Employees, Points }

    private static readonly Dictionary<Section, string> Titles = new()
    {
        [Section.Orders] = "Заказы", [Section.Customers] = "Клиенты", [Section.Products] = "Товары",
        [Section.Employees] = "Сотрудники", [Section.Points] = "Пункты выдачи"
    };

    // Заголовки колонок DataGrid и скрытые служебные поля
    private static readonly Dictionary<string, string> Headers = new()
    {
        ["Id"] = "ID", ["OrderNumber"] = "Номер", ["CreatedAt"] = "Оформлен", ["Status"] = "Статус",
        ["ArrivedAt"] = "Поступил в ПВЗ", ["IssuedAt"] = "Выдан", ["CustomerName"] = "Клиент",
        ["PickupPointCode"] = "ПВЗ", ["IssuedByName"] = "Выдал", ["Total"] = "Сумма",
        ["FullName"] = "ФИО", ["Phone"] = "Телефон", ["Email"] = "Email", ["Name"] = "Наименование",
        ["Sku"] = "Артикул", ["Price"] = "Цена", ["Position"] = "Должность", ["Code"] = "Код",
        ["City"] = "Город", ["Address"] = "Адрес", ["WorkingHours"] = "Режим работы"
    };
    private static readonly HashSet<string> Hidden = new() { "CustomerId", "PickupPointId", "IssuedByEmployeeId" };

    private Section _section = Section.Orders;
    private readonly bool _ready;

    public MainWindow()
    {
        InitializeComponent();
        StatusFilter.ItemsSource = new[] { "Все" }.Concat(OrderService.Statuses).ToList();
        StatusFilter.SelectedIndex = 0;
        _ready = true;
        Opened += (_, _) => LoadCurrent();
    }

    // ---------- Навигация и загрузка ----------

    private void Nav_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && Enum.TryParse<Section>(tag, out var section))
        {
            _section = section;
            LoadCurrent();
        }
    }

    private void Refresh_Click(object? sender, RoutedEventArgs e) => LoadCurrent();

    private void LoadCurrent()
    {
        try
        {
            IEnumerable<object> rows = _section switch
            {
                Section.Orders => LoadOrders(),
                Section.Customers => AppServices.Customers.GetAll(),
                Section.Products => AppServices.Products.GetAll(),
                Section.Employees => AppServices.Employees.GetAll(),
                _ => AppServices.PickupPoints.GetAll()
            };
            var list = rows.ToList();
            TitleText.Text = Titles[_section];
            FilterPanel.IsVisible = ItemsButton.IsVisible = ReportButton.IsVisible = _section == Section.Orders;
            MainGrid.ItemsSource = list;
            SetStatus($"Записей: {list.Count}", null);
        }
        catch (DataAccessException ex)
        {
            ShowError(ex.Message);
        }
    }

    private IReadOnlyList<Order> LoadOrders()
    {
        var status = StatusFilter.SelectedItem as string ?? "Все";
        var query = SearchBox.Text?.Trim() ?? "";
        var repo = AppServices.Orders;

        IEnumerable<Order> result = query.Length > 0 ? repo.Search(query)
            : status != "Все" ? repo.GetByStatus(status)
            : repo.GetAll();
        if (query.Length > 0 && status != "Все") result = result.Where(o => o.Status == status);
        return result.ToList();
    }

    private void Filter_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (_ready && _section == Section.Orders) LoadCurrent();
    }

    private void Search_Click(object? sender, RoutedEventArgs e) => LoadCurrent();

    private void Search_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) LoadCurrent();
    }

    private void MainGrid_AutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        if (Hidden.Contains(e.PropertyName)) { e.Cancel = true; return; }
        if (Headers.TryGetValue(e.PropertyName, out var header)) e.Column.Header = header;
    }

    // ---------- CRUD ----------

    private async void Add_Click(object? sender, RoutedEventArgs e) => await EditAsync(null);

    private async void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is null)
        {
            await Dialogs.ShowMessageAsync(this, "Изменение", "Выберите запись в таблице.");
            return;
        }
        await EditAsync(MainGrid.SelectedItem);
    }

    private async Task EditAsync(object? item)
    {
        try
        {
            switch (_section)
            {
                case Section.Orders:
                    await EditEntityAsync(new OrderEditWindow(item as Order), item as Order, AppServices.Orders); break;
                case Section.Customers:
                    await EditEntityAsync(new CustomerEditWindow(item as Customer), item as Customer, AppServices.Customers); break;
                case Section.Products:
                    await EditEntityAsync(new ProductEditWindow(item as Product), item as Product, AppServices.Products); break;
                case Section.Employees:
                    await EditEntityAsync(new EmployeeEditWindow(item as Employee), item as Employee, AppServices.Employees); break;
                default:
                    await EditEntityAsync(new PickupPointEditWindow(item as PickupPoint), item as PickupPoint, AppServices.PickupPoints); break;
            }
        }
        catch (DataAccessException ex)
        {
            ShowError(ex.Message);
        }
    }

    private async Task EditEntityAsync<T>(Window dialog, T? existing, IRepository<T> repo) where T : class
    {
        if (!await dialog.ShowDialog<bool>(this)) return;
        var entity = ((IEditDialog<T>)dialog).Result;
        if (existing is null) repo.Add(entity); else repo.Update(entity);
        LoadCurrent();
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        var item = MainGrid.SelectedItem;
        if (item is null)
        {
            await Dialogs.ShowMessageAsync(this, "Удаление", "Выберите запись в таблице.");
            return;
        }
        if (!await Dialogs.ConfirmAsync(this, "Удаление", "Удалить выбранную запись?")) return;

        try
        {
            switch (item)
            {
                case Order o: AppServices.Orders.Delete(o.Id); break;
                case Customer c: AppServices.Customers.Delete(c.Id); break;
                case Product p: AppServices.Products.Delete(p.Id); break;
                case Employee emp: AppServices.Employees.Delete(emp.Id); break;
                case PickupPoint pp: AppServices.PickupPoints.Delete(pp.Id); break;
            }
            LoadCurrent();
        }
        catch (DataAccessException ex)
        {
            ShowError(ex.Message); // например, нарушение внешнего ключа
        }
    }

    // ---------- Дополнительные окна ----------

    private async void Items_Click(object? sender, RoutedEventArgs e)
    {
        if (MainGrid.SelectedItem is not Order order)
        {
            await Dialogs.ShowMessageAsync(this, "Позиции заказа", "Выберите заказ в таблице.");
            return;
        }
        await new OrderItemsWindow(order).ShowDialog(this);
        LoadCurrent();
    }

    private async void Report_Click(object? sender, RoutedEventArgs e)
        => await new ReportWindow().ShowDialog(this);

    // ---------- Строка состояния ----------

    private void SetStatus(string count, string? error)
    {
        StatusCount.Text = count;
        StatusMessage.Text = error ?? "";
        StatusMessage.Foreground = error is null ? Brushes.Black : Brushes.Firebrick;
    }

    private void ShowError(string message)
    {
        SetStatus(StatusCount.Text ?? "", message);
        _ = Dialogs.ShowMessageAsync(this, "Ошибка", message);
    }
}
