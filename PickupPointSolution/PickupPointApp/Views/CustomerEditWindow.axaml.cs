using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class CustomerEditWindow : Window, IEditDialog<Customer>
{
    private readonly int _id;
    public Customer Result { get; private set; } = new();

    public CustomerEditWindow() => InitializeComponent();

    public CustomerEditWindow(Customer? customer) : this()
    {
        Title = customer is null ? "Новый клиент" : "Редактирование клиента";
        if (customer is null) return;
        _id = customer.Id;
        NameBox.Text = customer.FullName;
        PhoneBox.Text = customer.Phone;
        EmailBox.Text = customer.Email;
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        var c = new Customer
        {
            Id = _id, FullName = NameBox.Text?.Trim() ?? "",
            Phone = PhoneBox.Text?.Trim() ?? "", Email = EmailBox.Text?.Trim() ?? ""
        };
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidateCustomer(c))) return;
        Result = c;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
