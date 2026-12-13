using System.Text.Json;
using System.Text.Json.Serialization;

namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Exports and imports the currently implemented, provider-neutral portion of a creator shop.
/// Import is a pure reconstruction operation; it does not persist, publish, transact, or fulfill.
/// </summary>
public static class CreatorShopCatalog
{
    public const string SchemaId = "urn:the-singularity-workshop:economy:creator-shop-catalog";
    public const int CurrentSchemaVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>Produces deterministic JSON for shop, product, listing metadata, and variant identities currently in the domain model.</summary>
    public static string Export(EconomyShop shop)
    {
        ArgumentNullException.ThrowIfNull(shop);

        var document = new CatalogDocument
        {
            Schema = SchemaId,
            SchemaVersion = CurrentSchemaVersion,
            Shop = new ShopDocument
            {
                Id = shop.Id,
                OwnerId = shop.Owner.Value,
                Name = shop.Name,
                Products = shop.Products
                    .OrderBy(product => product.Id.Value.ToString("D"), StringComparer.Ordinal)
                    .Select(ToDocument)
                    .ToList()
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }

    /// <summary>
    /// Reconstructs a shop from a supported catalog document. If an existing shop has the same ID,
    /// identical canonical content is returned unchanged; different content is rejected.
    /// </summary>
    public static EconomyShop Import(string json, EconomyShop? existingShop = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        var document = JsonSerializer.Deserialize<CatalogDocument>(json, JsonOptions)
            ?? throw new JsonException("The creator shop catalog document is empty.");

        if (string.IsNullOrWhiteSpace(document.Schema))
            throw new JsonException("The creator shop catalog is missing its schema identifier.");
        if (!string.Equals(document.Schema, SchemaId, StringComparison.Ordinal))
            throw new NotSupportedException("The creator shop catalog schema identifier is not supported.");
        if (document.SchemaVersion != CurrentSchemaVersion)
            throw new NotSupportedException($"Creator shop catalog schema version {document.SchemaVersion} is not supported.");
        if (document.Shop is null)
            throw new JsonException("The creator shop catalog is missing its shop.");

        var shopDocument = document.Shop;
        if (shopDocument.Id == Guid.Empty || shopDocument.OwnerId == Guid.Empty)
            throw new JsonException("The creator shop catalog requires stable shop and owner identities.");
        if (string.IsNullOrWhiteSpace(shopDocument.Name))
            throw new JsonException("The creator shop catalog requires a shop name.");
        if (shopDocument.Products is null)
            throw new JsonException("The creator shop catalog is missing its product collection.");

        var products = shopDocument.Products.Select(FromDocument).ToArray();
        var imported = new EconomyShop(
            shopDocument.Id,
            new EconomyEntityId(shopDocument.OwnerId),
            shopDocument.Name,
            products);

        if (existingShop is null)
            return imported;
        if (existingShop.Id != imported.Id)
            throw new InvalidOperationException("The existing shop has a different identity from the imported catalog.");
        if (!string.Equals(Export(existingShop), Export(imported), StringComparison.Ordinal))
            throw new InvalidOperationException("The imported catalog conflicts with existing content for this shop identity.");

        return existingShop;
    }

    private static ProductDocument ToDocument(CommerceItem product) => new()
    {
        Id = product.Id.Value,
        SellerId = product.Seller.Value,
        Name = product.Name,
        PriceAmount = product.Price.Amount,
        PriceCurrency = product.Price.Currency,
        ExternalReference = product.ExternalReference?.ToString(),
        MicroBundleReference = product.MicroBundleReference,
        Kind = product.Kind,
        Variants = product.Variants
            .OrderBy(variant => variant.Id.ToString("D"), StringComparer.Ordinal)
            .Select(variant => new VariantDocument
            {
                Id = variant.Id,
                SellerSku = variant.SellerSku,
                Options = variant.Options
                    .OrderBy(option => option.Key, StringComparer.Ordinal)
                    .Select(option => new OptionDocument { Name = option.Key, Value = option.Value })
                    .ToList()
            })
            .ToList(),
        Description = product.Description,
        Category = product.Category,
        Tags = product.Tags.OrderBy(tag => tag, StringComparer.Ordinal).ToList(),
        Media = product.Media
            .OrderBy(reference => reference.Id.ToString("D"), StringComparer.Ordinal)
            .Select(reference => new MediaDocument
            {
                Id = reference.Id,
                Uri = reference.Uri.ToString(),
                MediaType = reference.MediaType,
                AltText = reference.AltText
            })
            .ToList(),
        CatalogState = product.CatalogState
    };

    private static CommerceItem FromDocument(ProductDocument product)
    {
        if (product is null)
            throw new JsonException("A creator shop catalog cannot contain a null product.");
        if (product.Id == Guid.Empty || product.SellerId == Guid.Empty)
            throw new JsonException("Every catalog product requires stable product and seller identities.");
        if (string.IsNullOrWhiteSpace(product.Name) || string.IsNullOrWhiteSpace(product.PriceCurrency))
            throw new JsonException("Every catalog product requires a name and price currency.");

        // Variants and their options were added as optional version-1 fields. Missing collections in
        // older version-1 documents therefore mean empty collections, not an invalid catalog.
        var variants = (product.Variants ?? new List<VariantDocument>()).Select(variant =>
        {
            if (variant is null)
                throw new JsonException("A catalog product cannot contain a null variant.");
            var options = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var option in variant.Options ?? new List<OptionDocument>())
            {
                if (option is null || !options.TryAdd(option.Name ?? string.Empty, option.Value ?? string.Empty))
                    throw new JsonException("Catalog variant option names must be present and unique.");
            }

            return new CommerceVariant(variant.Id, new CommerceItemId(product.Id), variant.SellerSku, options);
        }).ToArray();

        Uri? externalReference = null;
        if (product.ExternalReference is not null)
        {
            if (!Uri.TryCreate(product.ExternalReference, UriKind.RelativeOrAbsolute, out externalReference))
                throw new JsonException("A catalog product contains an invalid external reference.");
        }

        var media = (product.Media ?? new List<MediaDocument>()).Select(reference =>
        {
            if (reference is null || !Uri.TryCreate(reference.Uri, UriKind.RelativeOrAbsolute, out var uri))
                throw new JsonException("A catalog product contains an invalid media reference.");
            return new CommerceMediaReference(reference.Id, uri, reference.MediaType, reference.AltText);
        }).ToArray();

        return new CommerceItem(
            new CommerceItemId(product.Id),
            new EconomyEntityId(product.SellerId),
            product.Name,
            new Money(product.PriceAmount, product.PriceCurrency),
            externalReference,
            product.MicroBundleReference,
            product.Kind,
            variants,
            product.Description,
            product.Category,
            product.Tags,
            media,
            product.CatalogState);
    }

    private sealed class CatalogDocument
    {
        public CatalogDocument() { }
        public string? Schema { get; set; }
        public int SchemaVersion { get; set; }
        public ShopDocument? Shop { get; set; }
    }

    private sealed class ShopDocument
    {
        public ShopDocument() { }
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
        public string? Name { get; set; }
        public List<ProductDocument>? Products { get; set; }
    }

    private sealed class ProductDocument
    {
        public ProductDocument() { }
        public Guid Id { get; set; }
        public Guid SellerId { get; set; }
        public string? Name { get; set; }
        public decimal PriceAmount { get; set; }
        public string? PriceCurrency { get; set; }
        public string? ExternalReference { get; set; }
        public string? MicroBundleReference { get; set; }
        public CommerceProductKind Kind { get; set; }
        public List<VariantDocument>? Variants { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public List<string>? Tags { get; set; }
        public List<MediaDocument>? Media { get; set; }
        public CommerceCatalogEntryState CatalogState { get; set; }
    }

    private sealed class VariantDocument
    {
        public VariantDocument() { }
        public Guid Id { get; set; }
        public string? SellerSku { get; set; }
        public List<OptionDocument>? Options { get; set; }
    }

    private sealed class OptionDocument
    {
        public OptionDocument() { }
        public string? Name { get; set; }
        public string? Value { get; set; }
    }

    private sealed class MediaDocument
    {
        public MediaDocument() { }
        public Guid Id { get; set; }
        public string? Uri { get; set; }
        public string? MediaType { get; set; }
        public string? AltText { get; set; }
    }
}
