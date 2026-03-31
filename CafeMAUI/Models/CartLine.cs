using System.ComponentModel;

namespace CafeMAUI.Models;

public sealed class CartLine : INotifyPropertyChanged
{
    public required string MenuItemId { get; init; }
    public required string Name { get; init; }
    public decimal UnitPrice { get; init; }

    private int _quantity;

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 1) value = 1;
            if (_quantity == value) return;
            _quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(LineTotal));
        }
    }

    public decimal LineTotal => UnitPrice * Quantity;

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
