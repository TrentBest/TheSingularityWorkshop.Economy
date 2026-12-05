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

/// <summary>
/// Describes the creator's intended catalog state. Active means eligible for inclusion in a
/// creator-selected presentation; it does not mean publicly hosted, published, in stock, or purchasable.
/// </summary>
public enum CommerceCatalogEntryState
{
    Unspecified = 0,
    Draft = 1,
    Active = 2,
    Archived = 3
}

/// <summary>A stable pointer to creator-supplied media; the referenced bytes are not stored here.</summary>
public sealed record CommerceMediaReference
{
    public CommerceMediaReference(Guid id, Uri uri, string? mediaType = null, string? altText = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("A media reference identifier is required.", nameof(id));
        ArgumentNullException.ThrowIfNull(uri);
        if (mediaType is not null && string.IsNullOrWhiteSpace(mediaType))
            throw new ArgumentException("A media type must be non-empty when supplied.", nameof(mediaType));
        if (altText is not null && string.IsNullOrWhiteSpace(altText))
            throw new ArgumentException("Alternative text must be non-empty when supplied.", nameof(altText));

        Id = id;
        Uri = uri;
        MediaType = mediaType?.Trim();
        AltText = altText?.Trim();
    }

    public Guid Id { get; }
    public Uri Uri { get; }
    public string? MediaType { get; }
    public string? AltText { get; }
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
        IReadOnlyList<CommerceVariant>? variants = null,
        string? description = null,
        string? category = null,
        IReadOnlyList<string>? tags = null,
        IReadOnlyList<CommerceMediaReference>? media = null,
        CommerceCatalogEntryState catalogState = CommerceCatalogEntryState.Unspecified)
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
        if (description is not null && string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("A product description must be non-empty when supplied.", nameof(description));
        if (category is not null && string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("A product category must be non-empty when supplied.", nameof(category));
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind), "The commerce product kind is not supported.");
        if (!Enum.IsDefined(catalogState))
            throw new ArgumentOutOfRangeException(nameof(catalogState), "The catalog entry state is not supported.");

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

        var tagSnapshot = tags?.Select(tag =>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tag);
            return tag.Trim();
        }).ToArray() ?? Array.Empty<string>();
        if (tagSnapshot.Distinct(StringComparer.OrdinalIgnoreCase).Count() != tagSnapshot.Length)
            throw new ArgumentException("Product tags must be unique regardless of casing.", nameof(tags));

        var mediaSnapshot = media?.ToArray() ?? Array.Empty<CommerceMediaReference>();
        if (mediaSnapshot.Any(reference => reference is null))
            throw new ArgumentException("A product cannot contain null media references.", nameof(media));
        if (mediaSnapshot.Select(reference => reference.Id).Distinct().Count() != mediaSnapshot.Length)
            throw new ArgumentException("Media reference identifiers must be unique within a product.", nameof(media));

        Id = id;
        Seller = seller;
        Name = name.Trim();
        Price = price;
        ExternalReference = externalReference;
        MicroBundleReference = microBundleReference?.Trim();
        Kind = kind;
        Variants = Array.AsReadOnly(variantSnapshot);
        Description = description?.Trim();
        Category = category?.Trim();
        Tags = Array.AsReadOnly(tagSnapshot);
        Media = Array.AsReadOnly(mediaSnapshot);
        CatalogState = catalogState;
    }

    public CommerceItemId Id { get; }
    public EconomyEntityId Seller { get; }
    public string Name { get; }
    public Money Price { get; }
    public Uri? ExternalReference { get; }
    public string? MicroBundleReference { get; }
    public CommerceProductKind Kind { get; }
    public IReadOnlyList<CommerceVariant> Variants { get; }
    public string? Description { get; }
    public string? Category { get; }
    public IReadOnlyList<string> Tags { get; }
    public IReadOnlyList<CommerceMediaReference> Media { get; }
    public CommerceCatalogEntryState CatalogState { get; }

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
