using System.Collections.ObjectModel;
using CafeMAUI.Models;

namespace CafeMAUI.Pages;

public partial class OffersPage : ContentPage
{
    public ObservableCollection<OfferModel> Items { get; } = new();

    public OffersPage()
    {
        InitializeComponent();
        BindingContext = this;

        Items.Add(new OfferModel
        {
            Title = "Morning Saver",
            Badge = "8–11 AM",
            Details = "Get RM 2 off any Latte before 11 AM.",
            IsClaimed = false
        });

        Items.Add(new OfferModel
        {
            Title = "Pastry Pairing",
            Badge = "Combo",
            Details = "Buy any coffee + croissant and save RM 1.50.",
            IsClaimed = false
        });

        Items.Add(new OfferModel
        {
            Title = "Mellow Monday",
            Badge = "Weekly",
            Details = "Matcha Latte at RM 10.90 every Monday.",
            IsClaimed = false
        });

        UpdateClaimed();
    }

    private void UpdateClaimed()
    {
        var claimed = Items.Count(x => x.IsClaimed);
        ClaimedLabel.Text = $"{claimed} claimed today";
    }

    private async void OnClaimClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { CommandParameter: OfferModel offer }) return;

        if (offer.IsClaimed)
        {
            await DisplayAlertAsync("Already claimed", "You’ve already claimed this offer.", "OK");
            return;
        }

        offer.IsClaimed = true;
        // Refresh template binding (OfferModel isn't INotifyPropertyChanged on purpose: beginner-friendly)
        OffersCollection.ItemsSource = null;
        OffersCollection.ItemsSource = Items;

        UpdateClaimed();
        await DisplayAlertAsync("Claimed", $"{offer.Title} is now yours. Enjoy!", "Nice");
    }

    private void OnResetClicked(object? sender, EventArgs e)
    {
        foreach (var item in Items)
            item.IsClaimed = false;

        OffersCollection.ItemsSource = null;
        OffersCollection.ItemsSource = Items;
        UpdateClaimed();
    }

    private async void OnCartClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//cart");
    }
}

