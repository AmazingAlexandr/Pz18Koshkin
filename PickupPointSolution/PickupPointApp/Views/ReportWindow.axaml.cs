using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Data;

namespace PickupPointApp;

public partial class ReportWindow : Window
{
    public ReportWindow()
    {
        InitializeComponent();
        FromPicker.SelectedDate = DateTime.Today.AddMonths(-3);
        ToPicker.SelectedDate = DateTime.Today.AddMonths(1);
    }

    private void ReportGrid_AutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        e.Column.Header = e.PropertyName switch
        {
            "Code" => "ПВЗ", "City" => "Город", "Address" => "Адрес",
            "IssuedCount" => "Выдано заказов", _ => e.Column.Header
        };
    }

    private void Build_Click(object? sender, RoutedEventArgs e)
    {
        if (FromPicker.SelectedDate is not { } from || ToPicker.SelectedDate is not { } to)
        {
            FormHelper.ShowErrors(ErrorText, new[] { "Укажите обе даты периода." });
            return;
        }
        try
        {
            ReportGrid.ItemsSource = AppServices.Reports.GetIssuedByPoint(from, to).ToList();
            ErrorText.IsVisible = false;
        }
        catch (Exception ex) when (ex is DataAccessException or ArgumentException)
        {
            FormHelper.ShowErrors(ErrorText, new[] { ex.Message });
        }
    }
}
