using System.Text.Json;
using Avalonia.Controls;
using PickupPointApp.Core.Data;
using PickupPointApp.Core.Repositories;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

/// <summary>Читает строку подключения из appsettings.json и хранит репозитории.</summary>
public static class AppServices
{
    private const string DefaultConnectionString =
        "Server=localhost;Port=3306;Database=PickupPointDB;User Id=pvz;Password=pvz_pass;CharSet=utf8mb4;";

    public static IDbConnectionFactory Factory { get; }
    public static PickupPointRepository PickupPoints { get; }
    public static EmployeeRepository Employees { get; }
    public static CustomerRepository Customers { get; }
    public static ProductRepository Products { get; }
    public static OrderRepository Orders { get; }
    public static OrderItemRepository OrderItems { get; }
    public static ReportRepository Reports { get; }
    public static OrderService OrderService { get; } = new();

    static AppServices()
    {
        Factory = new DbConnectionFactory(LoadConnectionString());
        PickupPoints = new PickupPointRepository(Factory);
        Employees = new EmployeeRepository(Factory);
        Customers = new CustomerRepository(Factory);
        Products = new ProductRepository(Factory);
        Orders = new OrderRepository(Factory);
        OrderItems = new OrderItemRepository(Factory);
        Reports = new ReportRepository(Factory);
    }

    private static string LoadConnectionString()
    {
        // В Docker строка подключения приходит из переменной окружения
        var fromEnv = Environment.GetEnvironmentVariable("PVZ_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(fromEnv)) return fromEnv;

        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var stream = File.OpenRead(path);
            using var doc = JsonDocument.Parse(stream);
            var cs = doc.RootElement.GetProperty("ConnectionStrings").GetProperty("PickupPointDB").GetString();
            return string.IsNullOrWhiteSpace(cs) ? DefaultConnectionString : cs;
        }
        catch (Exception)
        {
            return DefaultConnectionString;
        }
    }
}

/// <summary>Диалог редактирования сущности: после Close(true) результат лежит в Result.</summary>
public interface IEditDialog<out T>
{
    T Result { get; }
}

/// <summary>В Avalonia нет MessageBox — делаем свой.</summary>
public static class Dialogs
{
    public static Task ShowMessageAsync(Window owner, string title, string text)
        => ShowAsync(owner, title, text, false);

    public static Task<bool> ConfirmAsync(Window owner, string title, string text)
        => ShowAsync(owner, title, text, true);

    private static async Task<bool> ShowAsync(Window owner, string title, string text, bool confirm)
    {
        var dlg = new Window
        {
            Title = title, Width = 420, SizeToContent = SizeToContent.Height,
            CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var ok = new Button { Content = confirm ? "Да" : "OK", MinWidth = 90, IsDefault = true,
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        ok.Click += (_, _) => dlg.Close(true);
        var buttons = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Spacing = 8 };
        buttons.Children.Add(ok);
        if (confirm)
        {
            var no = new Button { Content = "Нет", MinWidth = 90, IsCancel = true,
                HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center };
            no.Click += (_, _) => dlg.Close(false);
            buttons.Children.Add(no);
        }
        var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 16 };
        panel.Children.Add(new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap });
        panel.Children.Add(buttons);
        dlg.Content = panel;
        return await dlg.ShowDialog<bool>(owner);
    }
}

public static class FormHelper
{
    /// <summary>Показывает ошибки в TextBlock. Возвращает true, если ошибки есть.</summary>
    public static bool ShowErrors(TextBlock target, IReadOnlyList<string> errors)
    {
        target.Text = string.Join("\n", errors);
        target.IsVisible = errors.Count > 0;
        return errors.Count > 0;
    }

    public static decimal ParseDecimal(string? text)
        => decimal.TryParse(text?.Trim().Replace(',', '.'),
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : 0m;
}
