using CafeMAUI.Models;
using CafeMAUI.State;

namespace CafeMAUI.Pages;

public partial class CartPage : ContentPage
{
    public CartPage()
    {
        InitializeComponent();
        CartCollection.ItemsSource = AppState.CartLines;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AppState.CartChanged += OnCartChanged;
        RefreshChrome();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AppState.CartChanged -= OnCartChanged;
    }

    private void OnCartChanged(object? sender, EventArgs e) => MainThread.BeginInvokeOnMainThread(RefreshChrome);

    private void RefreshChrome()
    {
        var hasItems = AppState.CartLines.Count > 0;
        EmptyState.IsVisible = !hasItems;
        CartCollection.IsVisible = hasItems;
        SubtotalLabel.Text = $"RM {AppState.Subtotal:0.00}";
    }

    private void OnMinusClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: CartLine line }) return;
        AppState.DecrementLine(line);
    }

    private void OnPlusClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: CartLine line }) return;
        AppState.IncrementLine(line);
    }

    private void OnRemoveClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: CartLine line }) return;
        AppState.RemoveLine(line);
    }

    private async void OnClearClicked(object? sender, EventArgs e)
    {
        if (AppState.CartLines.Count == 0) return;
        var ok = await DisplayAlertAsync("Clear cart?", "Remove all items from your cart.", "Clear", "Cancel");
        if (!ok) return;
        AppState.ClearCart();
    }

    private async void OnOrderNowClicked(object? sender, EventArgs e)
    {
        if (AppState.CartLines.Count == 0)
        {
            await DisplayAlertAsync("Cart empty", "Add items from the menu first.", "OK");
            return;
        }

        var total = AppState.Subtotal;
        await DisplayAlertAsync("Order placed", $"Thank you! Your total is RM {total:0.00}. We’ll start preparing your order.", "OK");
        AppState.ClearCart();
    }

    private async void OnGoToMenuClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//menu");
    }
}
