using CafeMAUI.Models;
using CafeMAUI.State;

namespace CafeMAUI.Pages;

public partial class HomePage : ContentPage
{
    private static readonly MenuItemModel TodaySpecial = new()
    {
        Id = "caramel-oat",
        Name = "Caramel Oat Latte",
        Description = "Silky espresso with oat milk + caramel.",
        Price = 11.90m,
        Category = "Signature"
    };

    public HomePage()
    {
        InitializeComponent();
        UpdateCartBadge();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AppState.CartChanged += OnCartChanged;
        UpdateCartBadge();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AppState.CartChanged -= OnCartChanged;
    }

    private void OnCartChanged(object? sender, EventArgs e) => MainThread.BeginInvokeOnMainThread(UpdateCartBadge);

    private void UpdateCartBadge() => OrderCountLabel.Text = AppState.TotalQuantity.ToString();

    private async void OnCartBadgeTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//cart");
    }

    private async void OnViewMenuClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//menu");
    }

    private async void OnViewOffersClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//offers");
    }

    private void OnAddSpecialClicked(object? sender, EventArgs e)
    {
        AppState.AddOrIncrement(TodaySpecial);
    }
}

