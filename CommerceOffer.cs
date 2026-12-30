namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Describes whether a seller has made a specific product (or variant) available on a
/// commerce channel. An offer is separate from catalog identity and from stock custody.
/// </summary>
public enum CommerceOfferState
{
    Unspecified = 0,
    Draft = 1,
    Available = 2,
    Suspended = 3,
    Withdrawn = 4
}

/// <summary>
/// A provider-neutral offer snapshot. A missing price means that no purchase quote has
/// been configured; it is never interpreted as a zero-price offer. Availability here is
/// seller intent only and does not assert stock, reservation, checkout, or fulfillment.
/// </summary>
public sealed record CommerceOffer
{
    public CommerceOffer(
        Guid id,
        CommerceItem item,
        Guid? variantId = null,
        Money? price = null,
        CommerceOfferState state = CommerceOfferState.Draft)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("An offer identifier is required.", nameof(id));
        ArgumentNullException.ThrowIfNull(item);
        if (!Enum.IsDefined(state))
            throw new ArgumentOutOfRangeException(nameof(state), "The offer state is not supported.");
        if (variantId is Guid selectedVariantId &&
            !item.Variants.Any(variant => variant.Id == selectedVariantId))
            throw new ArgumentException("The selected variant must belong to the offered product.", nameof(variantId));
        if (price is Money quote && (quote.Amount <= 0m || string.IsNullOrWhiteSpace(quote.Currency)))
            throw new ArgumentException("A configured offer price must be positive and have a currency.", nameof(price));

        Id = id;
        Item = item;
        VariantId = variantId;
        Price = price;
        State = state;
    }

    public Guid Id { get; }
    public CommerceItem Item { get; }
    public Guid? VariantId { get; }
    public Money? Price { get; }
    public CommerceOfferState State { get; }

    /// <summary>
    /// True only when the seller has explicitly made this offer available and configured
    /// a positive quote. This does not assert stock or guarantee a successful purchase.
    /// </summary>
    public bool IsPurchasable => State == CommerceOfferState.Available && Price.HasValue;
}
