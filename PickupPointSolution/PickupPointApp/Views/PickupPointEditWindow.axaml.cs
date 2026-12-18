using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class PickupPointEditWindow : Window, IEditDialog<PickupPoint>
{
    private readonly int _id;
    public PickupPoint Result { get; private set; } = new();

    public PickupPointEditWindow() => InitializeComponent();

    public PickupPointEditWindow(PickupPoint? point) : this()
    {
        Title = point is null ? "Новый ПВЗ" : "Редактирование ПВЗ";
        if (point is null) return;
        _id = point.Id;
        CodeBox.Text = point.Code;
        CityBox.Text = point.City;
        AddressBox.Text = point.Address;
        HoursBox.Text = point.WorkingHours;
        PhoneBox.Text = point.Phone;
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        var p = new PickupPoint
        {
            Id = _id, Code = CodeBox.Text?.Trim() ?? "", City = CityBox.Text?.Trim() ?? "",
            Address = AddressBox.Text?.Trim() ?? "", WorkingHours = HoursBox.Text?.Trim() ?? "",
            Phone = PhoneBox.Text?.Trim() ?? ""
        };
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidatePickupPoint(p))) return;
        Result = p;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
