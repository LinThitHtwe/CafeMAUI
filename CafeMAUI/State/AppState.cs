using System.Collections.ObjectModel;
using CafeMAUI.Models;

namespace CafeMAUI.State;

public static class AppState
{
    public static ObservableCollection<CartLine> CartLines { get; } = new();

    public static event EventHandler? CartChanged;

    public static int TotalQuantity => CartLines.Sum(l => l.Quantity);

    public static decimal Subtotal => CartLines.Sum(l => l.LineTotal);

    public static void AddOrIncrement(MenuItemModel item, int quantity = 1)
    {
        if (quantity <= 0) return;

        var line = CartLines.FirstOrDefault(l => l.MenuItemId == item.Id);
        if (line is not null)
            line.Quantity += quantity;
        else
            CartLines.Add(new CartLine
            {
                MenuItemId = item.Id,
                Name = item.Name,
                UnitPrice = item.Price,
                Quantity = quantity
            });

        NotifyCartChanged();
    }

    public static void IncrementLine(CartLine line)
    {
        var existing = CartLines.FirstOrDefault(l => l.MenuItemId == line.MenuItemId);
        if (existing is null) return;
        existing.Quantity++;
        NotifyCartChanged();
    }

    public static void DecrementLine(CartLine line)
    {
        var existing = CartLines.FirstOrDefault(l => l.MenuItemId == line.MenuItemId);
        if (existing is null) return;

        if (existing.Quantity > 1)
            existing.Quantity--;
        else
            CartLines.Remove(existing);

        NotifyCartChanged();
    }

    public static void RemoveLine(CartLine line)
    {
        var existing = CartLines.FirstOrDefault(l => l.MenuItemId == line.MenuItemId);
        if (existing is null) return;
        CartLines.Remove(existing);
        NotifyCartChanged();
    }

    public static void ClearCart()
    {
        CartLines.Clear();
        NotifyCartChanged();
    }

    private static void NotifyCartChanged() => CartChanged?.Invoke(null, EventArgs.Empty);
}
