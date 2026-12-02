using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SatisTakip;

public sealed class CartItem : INotifyPropertyChanged
{
    public Product Product { get; }
    public string Name => Product.Name;
    public decimal UnitPrice => Product.Price;
    public decimal UnitCost => Product.CostPrice;
    public string UnitPriceText => $"{UnitPrice:N2} TL / {Product.Unit}";
    public decimal QuantityStep => ProductQuantity.Step(Product.Unit);
    public string QuantityDisplay => ProductQuantity.Format(Quantity, Product.Unit);

    private decimal quantity;
    public decimal Quantity
    {
        get => quantity;
        set
        {
            if (quantity == value)
            {
                return;
            }

            if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Miktar sıfırdan büyük olmalıdır.");
            quantity = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LineTotal));
            OnPropertyChanged(nameof(CostTotal));
            OnPropertyChanged(nameof(QuantityDisplay));
        }
    }

    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2, MidpointRounding.AwayFromZero);
    public decimal CostTotal => Math.Round(UnitCost * Quantity, 2, MidpointRounding.AwayFromZero);

    public CartItem(Product product)
    {
        Product = product;
        quantity = ProductQuantity.InitialQuantity(product.Unit);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
