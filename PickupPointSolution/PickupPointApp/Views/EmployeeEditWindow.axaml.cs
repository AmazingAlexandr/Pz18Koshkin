using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class EmployeeEditWindow : Window, IEditDialog<Employee>
{
    private readonly int _id;
    public Employee Result { get; private set; } = new();

    public EmployeeEditWindow() => InitializeComponent();

    public EmployeeEditWindow(Employee? employee) : this()
    {
        Title = employee is null ? "Новый сотрудник" : "Редактирование сотрудника";
        var points = AppServices.PickupPoints.GetAll(); // справочник из БД
        PointBox.ItemsSource = points;
        if (employee is null) return;
        _id = employee.Id;
        NameBox.Text = employee.FullName;
        PositionBox.Text = employee.Position;
        PhoneBox.Text = employee.Phone;
        PointBox.SelectedItem = points.FirstOrDefault(p => p.Id == employee.PickupPointId);
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        var emp = new Employee
        {
            Id = _id, FullName = NameBox.Text?.Trim() ?? "", Position = PositionBox.Text?.Trim() ?? "",
            Phone = PhoneBox.Text?.Trim() ?? "",
            PickupPointId = (PointBox.SelectedItem as PickupPoint)?.Id ?? 0
        };
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidateEmployee(emp))) return;
        Result = emp;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
