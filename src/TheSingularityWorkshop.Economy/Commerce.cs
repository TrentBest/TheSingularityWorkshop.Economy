namespace TheSingularityWorkshop.Economy;

public readonly record struct CommerceItemId(Guid Value)
{
    public static CommerceItemId New() => new(Guid.NewGuid());
}

/// <summary>Classifies a catalog product without implying fulfillment or transaction behavior.</summary>
public enum CommerceProductKind
{
    Unspecified = 0,
    Physical = 1,
    Digital = 2,
    Service = 3,
    Bundle = 4
}

/// <summary>A creator-defined configuration of a product, with identity independent of its seller SKU.</summary>
public sealed record CommerceVariant
{
    public CommerceVariant(
        Guid id,
        CommerceItemId productId,
        string? sellerSku = null,
        IReadOnlyDictionary<string, string>? options = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A commerce variant identifier is required.", nameof(id));
        if (productId.Value == Guid.Empty)
            throw new ArgumentException("A commerce variant must identify its product.", nameof(productId));
        if (sellerSku is not null && string.IsNullOrWhiteSpace(sellerSku))
            throw new ArgumentException("A seller SKU must be non-empty when supplied.", nameof(sellerSku));

        var snapshot = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (options is not null)
        {
            foreach (var option in options)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(option.Key);
                ArgumentException.ThrowIfNullOrWhiteSpace(option.Value);
                if (!snapshot.TryAdd(option.Key.Trim(), option.Value.Trim()))
                    throw new ArgumentException("Variant option names must be unique.", nameof(options));
            }
        }

        if (snapshot.Keys.Distinct(StringComparer.OrdinalIgnoreCase).Count() != snapshot.Count)
            throw new ArgumentException("Variant option names must be unique regardless of casing.", nameof(options));

        Id = id;
        ProductId = productId;
        SellerSku = sellerSku?.Trim();
        Options = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(snapshot);
    }

    public Guid Id { get; }
    public CommerceItemId ProductId { get; }
    public string? SellerSku { get; }
    public IReadOnlyDictionary<string, string> Options { get; }
}

/// <summary>Describes a valid product or service without owning its rich presentation.</summary>
public sealed record CommerceItem
{
    public CommerceItem(
        CommerceItemId id,
        EconomyEntityId seller,
        string name,
        Money price,
        Uri? externalReference = null,
        string? microBundleReference = null,
        CommerceProductKind kind = CommerceProductKind.Unspecified,
        IReadOnlyList<CommerceVariant>? variants = null)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("A commerce item identifier is required.", nameof(id));
        if (seller.Value == Guid.Empty)
            throw new ArgumentException("A commerce item seller is required.", nameof(seller));
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (price.Amount < 0m || string.IsNullOrWhiteSpace(price.Currency))
            throw new ArgumentException("A commerce item requires a valid non-negative price.", nameof(price));
        if (microBundleReference is not null && string.IsNullOrWhiteSpace(microBundleReference))
            throw new ArgumentException("A MicroBundle reference must be non-empty when supplied.", nameof(microBundleReference));
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), "The commerce product kind is not supported.");

        var variantSnapshot = variants?.ToArray() ?? Array.Empty<CommerceVariant>();
        if (variantSnapshot.Any(variant => variant is null))
            throw new ArgumentException("A product cannot contain null variants.", nameof(variants));
        if (variantSnapshot.Any(variant => variant.ProductId != id))
            throw new ArgumentException("Every variant must belong to this product.", nameof(variants));
        if (variantSnapshot.Select(variant => variant.Id).Distinct().Count() != variantSnapshot.Length)
            throw new ArgumentException("Variant identifiers must be unique within a product.", nameof(variants));
        var skus = variantSnapshot.Where(variant => variant.SellerSku is not null)
            .Select(variant => variant.SellerSku!);
        if (skus.Distinct(StringComparer.OrdinalIgnoreCase).Count() != skus.Count())
            throw new ArgumentException("Seller SKUs must be unique within a product.", nameof(variants));

        Id = id;
        Seller = seller;
        Name = name.Trim();
        Price = price;
        ExternalReference = externalReference;
        MicroBundleReference = microBundleReference?.Trim();
        Kind = kind;
        Variants = Array.AsReadOnly(variantSnapshot);
    }

    public CommerceItemId Id { get; }
    public EconomyEntityId Seller { get; }
    public string Name { get; }
    public Money Price { get; }
    public Uri? ExternalReference { get; }
    public string? MicroBundleReference { get; }
    public CommerceProductKind Kind { get; }
    public IReadOnlyList<CommerceVariant> Variants { get; }

    public void Deconstruct(
        out CommerceItemId id,
        out EconomyEntityId seller,
        out string name,
        out Money price,
        out Uri? externalReference,
        out string? microBundleReference)
    {
        id = Id;
        seller = Seller;
        name = Name;
        price = Price;
        externalReference = ExternalReference;
        microBundleReference = MicroBundleReference;
    }
}

/// <summary>A marketplace's immutable offer to list a canonical commerce item.</summary>
public sealed record MarketplaceOffer
{
    public MarketplaceOffer(
        Guid id,
        CommerceItem item,
        EconomyEntityId marketplace,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A marketplace offer identifier is required.", nameof(id));
        ArgumentNullException.ThrowIfNull(item);
        if (marketplace.Value == Guid.Empty)
            throw new ArgumentException("A marketplace identity is required.", nameof(marketplace));

        Id = id;
        Item = item;
        Marketplace = marketplace;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public CommerceItem Item { get; }
    public EconomyEntityId Marketplace { get; }
    public DateTimeOffset CreatedAt { get; }

    public void Deconstruct(
        out Guid id,
        out CommerceItem item,
        out EconomyEntityId marketplace,
        out DateTimeOffset createdAt)
    {
        id = Id;
        item = Item;
        marketplace = Marketplace;
        createdAt = CreatedAt;
    }
}
