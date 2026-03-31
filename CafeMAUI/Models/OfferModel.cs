namespace CafeMAUI.Models;

public sealed class OfferModel
{
    public required string Title { get; init; }
    public required string Details { get; init; }
    public required string Badge { get; init; }

    public bool IsClaimed { get; set; }
    public string ClaimLabel => IsClaimed ? "Claimed" : "Claim";
}

