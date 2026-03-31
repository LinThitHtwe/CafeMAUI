using System.Collections.ObjectModel;
using CafeMAUI.Models;
using CafeMAUI.State;

namespace CafeMAUI.Pages;

public partial class MenuPage : ContentPage
{
    private readonly List<MenuItemModel> _allItems;

    public ObservableCollection<MenuItemModel> Items { get; } = new();

    public MenuPage()
    {
        InitializeComponent();

        _allItems =
        [
            new()
            {
                Id = "espresso",
                Name = "Espresso",
                Description = "Short, bold shot with deep aroma.",
                Price = 7.90m,
                Category = "Coffee",
                ImageFile = "espresso.jpg"
            },
            new()
            {
                Id = "americano",
                Name = "Americano",
                Description = "Espresso topped with hot water — clean finish.",
                Price = 8.50m,
                Category = "Coffee",
                ImageFile = "americano.jpg"
            },
            new()
            {
                Id = "caffe-latte",
                Name = "Caffè Latte",
                Description = "Smooth espresso + steamed milk.",
                Price = 10.90m,
                Category = "Milk Coffee",
                ImageFile = "caffe_latte.jpg"
            },
            new()
            {
                Id = "caramel-oat",
                Name = "Caramel Oat Latte",
                Description = "Oat milk, caramel, mellow espresso.",
                Price = 11.90m,
                Category = "Signature",
                ImageFile = "caramel_oat_latte.jpg"
            },
            new()
            {
                Id = "matcha-latte",
                Name = "Matcha Latte",
                Description = "Ceremonial-style matcha with creamy milk.",
                Price = 12.50m,
                Category = "Tea",
                ImageFile = "matcha_latte.jpg"
            },
            new()
            {
                Id = "croissant",
                Name = "Croissant",
                Description = "Flaky, buttery — baked until golden.",
                Price = 6.90m,
                Category = "Pastry",
                ImageFile = "croissant.jpg"
            },
            new()
            {
                Id = "banana-bread",
                Name = "Banana Bread",
                Description = "Moist slice with a warm, nutty note.",
                Price = 7.50m,
                Category = "Bake",
                ImageFile = "banana_bread.jpg"
            }
        ];

        BindingContext = this;
        ApplyFilter(string.Empty);
    }

    private void ApplyFilter(string query)
    {
        query = (query ?? string.Empty).Trim();

        IEnumerable<MenuItemModel> filtered = _allItems;
        if (!string.IsNullOrWhiteSpace(query))
        {
            filtered = filtered.Where(x =>
                x.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        Items.Clear();
        foreach (var item in filtered)
            Items.Add(item);
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e) => ApplyFilter(e.NewTextValue);

    private void OnResetClicked(object? sender, EventArgs e)
    {
        SearchEntry.Text = string.Empty;
        ApplyFilter(string.Empty);
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: MenuItemModel item }) return;
        AppState.AddOrIncrement(item);
    }

    private async void OnCartClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cart");
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection?.FirstOrDefault() is not MenuItemModel item)
            return;

        MenuCollection.SelectedItem = null;
        await DisplayAlertAsync(item.Name, $"{item.Description}\n\n{item.PriceLabel}", "Nice");
    }
}

