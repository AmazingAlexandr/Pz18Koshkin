using Avalonia.Controls;
using Avalonia.Interactivity;
using PickupPointApp.Core.Models;
using PickupPointApp.Core.Services;

namespace PickupPointApp;

public partial class ProductEditWindow : Window, IEditDialog<Product>
{
    private readonly int _id;
    public Product Result { get; private set; } = new();

    public ProductEditWindow() => InitializeComponent();

    public ProductEditWindow(Product? product) : this()
    {
        Title = product is null ? "Новый товар" : "Редактирование товара";
        if (product is null) return;
        _id = product.Id;
        NameBox.Text = product.Name;
        SkuBox.Text = product.Sku;
        PriceBox.Text = product.Price.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        var p = new Product
        {
            Id = _id, Name = NameBox.Text?.Trim() ?? "", Sku = SkuBox.Text?.Trim() ?? "",
            Price = FormHelper.ParseDecimal(PriceBox.Text)
        };
        if (FormHelper.ShowErrors(ErrorText, EntityValidator.ValidateProduct(p))) return;
        Result = p;
        Close(true);
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) => Close(false);
}
