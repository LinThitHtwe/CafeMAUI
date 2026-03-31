namespace CafeMAUI.Models;

public sealed class MenuItemModel
{
    /// <summary>Stable key for cart lines (unique per menu item).</summary>
    public required string Id { get; init; }

    public required string Name { get; init; }
    public required string Description { get; init; }
    public required decimal Price { get; init; }
    public required string Category { get; init; }

    // Put your images in Resources/Images and set this to the filename, e.g. "espresso.jpg"
    public string? ImageFile { get; init; }

    public string PriceLabel => $"RM {Price:0.00}";
}

