namespace TheSingularityWorkshop.Economy;

/// <summary>
/// Applies explicit creator edits to an immutable shop catalog snapshot.
/// Each operation returns a new shop and leaves the supplied snapshot unchanged.
/// This type does not persist, publish, transact, reserve stock, or fulfill orders.
/// </summary>
public static class CreatorShopCatalogEditor
{
    /// <summary>Adds a product while preserving the shop and all existing product identities.</summary>
    public static EconomyShop AddProduct(EconomyShop shop, CommerceItem product)
    {
        ArgumentNullException.ThrowIfNull(shop);
        ArgumentNullException.ThrowIfNull(product);

        if (shop.Products.Any(existing => existing.Id == product.Id))
            throw new InvalidOperationException($"Product '{product.Id.Value}' already exists in shop '{shop.Id}'.");

        return CreateSnapshot(shop, shop.Products.Append(product));
    }

    /// <summary>
    /// Replaces an existing product. The replacement must retain the product's stable identity.
    /// </summary>
    public static EconomyShop ReplaceProduct(EconomyShop shop, CommerceItem product)
    {
        ArgumentNullException.ThrowIfNull(shop);
        ArgumentNullException.ThrowIfNull(product);

        var index = FindProductIndex(shop, product.Id);
        if (index < 0)
            throw new KeyNotFoundException($"Product '{product.Id.Value}' does not exist in shop '{shop.Id}'.");

        if (product.Seller != shop.Owner)
            throw new ArgumentException("A shop product must belong to the shop owner.", nameof(product));

        var products = shop.Products.ToArray();
        products[index] = product;
        return CreateSnapshot(shop, products);
    }

    /// <summary>Renames a product without changing its identity, seller, price, or other listing data.</summary>
    public static EconomyShop RenameProduct(EconomyShop shop, CommerceItemId productId, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return UpdateProduct(shop, productId, product => Copy(product, name: name));
    }

    /// <summary>Sets or clears a product description without rebuilding its identity or price.</summary>
    public static EconomyShop SetDescription(EconomyShop shop, CommerceItemId productId, string? description) =>
        UpdateProduct(shop, productId, product => Copy(product, description: description, replaceDescription: true));

    /// <summary>Sets or clears a product category without rebuilding its identity or price.</summary>
    public static EconomyShop SetCategory(EconomyShop shop, CommerceItemId productId, string? category) =>
        UpdateProduct(shop, productId, product => Copy(product, category: category, replaceCategory: true));

    /// <summary>Replaces the product's tags with an immutable snapshot.</summary>
    public static EconomyShop SetTags(EconomyShop shop, CommerceItemId productId, IReadOnlyList<string>? tags) =>
        UpdateProduct(shop, productId, product => Copy(product, tags: tags, replaceTags: true));

    /// <summary>Replaces the product's media references with an immutable snapshot.</summary>
    public static EconomyShop SetMedia(EconomyShop shop, CommerceItemId productId, IReadOnlyList<CommerceMediaReference>? media) =>
        UpdateProduct(shop, productId, product => Copy(product, media: media, replaceMedia: true));

    /// <summary>Changes catalog presentation intent; this does not publish or make an item purchasable.</summary>
    public static EconomyShop SetCatalogState(EconomyShop shop, CommerceItemId productId, CommerceCatalogEntryState state) =>
        UpdateProduct(shop, productId, product => Copy(product, catalogState: state));

    /// <summary>Adds a variant while preserving all existing variant identities.</summary>
    public static EconomyShop AddVariant(EconomyShop shop, CommerceItemId productId, CommerceVariant variant)
    {
        ArgumentNullException.ThrowIfNull(variant);
        return UpdateProduct(shop, productId, product =>
        {
            if (variant.ProductId != productId)
                throw new ArgumentException("A variant must belong to the target product.", nameof(variant));
            if (product.Variants.Any(existing => existing.Id == variant.Id))
                throw new InvalidOperationException($"Variant '{variant.Id}' already exists on product '{productId.Value}'.");
            return Copy(product, variants: product.Variants.Append(variant).ToArray(), replaceVariants: true);
        });
    }

    /// <summary>Replaces a variant while retaining its stable identity and parent product.</summary>
    public static EconomyShop ReplaceVariant(
        EconomyShop shop,
        CommerceItemId productId,
        Guid variantId,
        CommerceVariant replacement)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        if (variantId == Guid.Empty)
            throw new ArgumentException("A variant identifier is required.", nameof(variantId));
        if (replacement.Id != variantId)
            throw new ArgumentException("A replacement must retain the variant's stable identifier.", nameof(replacement));
        if (replacement.ProductId != productId)
            throw new ArgumentException("A variant must belong to the target product.", nameof(replacement));

        return UpdateProduct(shop, productId, product =>
        {
            var variants = product.Variants.ToArray();
            var index = Array.FindIndex(variants, existing => existing.Id == variantId);
            if (index < 0)
                throw new KeyNotFoundException($"Variant '{variantId}' does not exist on product '{productId.Value}'.");
            variants[index] = replacement;
            return Copy(product, variants: variants, replaceVariants: true);
        });
    }

    /// <summary>Removes a variant by its stable identity.</summary>
    public static EconomyShop RemoveVariant(EconomyShop shop, CommerceItemId productId, Guid variantId)
    {
        if (variantId == Guid.Empty)
            throw new ArgumentException("A variant identifier is required.", nameof(variantId));
        return UpdateProduct(shop, productId, product =>
        {
            var variants = product.Variants.Where(variant => variant.Id != variantId).ToArray();
            if (variants.Length == product.Variants.Count)
                throw new KeyNotFoundException($"Variant '{variantId}' does not exist on product '{productId.Value}'.");
            return Copy(product, variants: variants, replaceVariants: true);
        });
    }

    /// <summary>Sets or clears a variant's seller SKU without changing its identity or options.</summary>
    public static EconomyShop SetVariantSku(
        EconomyShop shop,
        CommerceItemId productId,
        Guid variantId,
        string? sellerSku) =>
        UpdateVariant(shop, productId, variantId, variant =>
            new CommerceVariant(variant.Id, variant.ProductId, sellerSku, variant.Options));

    /// <summary>Replaces a variant's option values while preserving its identity and seller SKU.</summary>
    public static EconomyShop SetVariantOptions(
        EconomyShop shop,
        CommerceItemId productId,
        Guid variantId,
        IReadOnlyDictionary<string, string>? options) =>
        UpdateVariant(shop, productId, variantId, variant =>
            new CommerceVariant(variant.Id, variant.ProductId, variant.SellerSku, options));

    private static EconomyShop UpdateVariant(
        EconomyShop shop,
        CommerceItemId productId,
        Guid variantId,
        Func<CommerceVariant, CommerceVariant> update)
    {
        if (variantId == Guid.Empty)
            throw new ArgumentException("A variant identifier is required.", nameof(variantId));
        return UpdateProduct(shop, productId, product =>
        {
            var variants = product.Variants.ToArray();
            var index = Array.FindIndex(variants, variant => variant.Id == variantId);
            if (index < 0)
                throw new KeyNotFoundException($"Variant '{variantId}' does not exist on product '{productId.Value}'.");
            variants[index] = update(variants[index]);
            return Copy(product, variants: variants, replaceVariants: true);
        });
    }

    /// <summary>Removes an existing product by stable identity.</summary>
    public static EconomyShop RemoveProduct(EconomyShop shop, CommerceItemId productId)
    {
        ArgumentNullException.ThrowIfNull(shop);
        if (productId.Value == Guid.Empty)
            throw new ArgumentException("A product identifier is required.", nameof(productId));

        var products = shop.Products.Where(product => product.Id != productId).ToArray();
        if (products.Length == shop.Products.Count)
            throw new KeyNotFoundException($"Product '{productId.Value}' does not exist in shop '{shop.Id}'.");

        return CreateSnapshot(shop, products);
    }

    /// <summary>Renames a shop without changing its identity, owner, or catalog.</summary>
    public static EconomyShop RenameShop(EconomyShop shop, string name)
    {
        ArgumentNullException.ThrowIfNull(shop);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new EconomyShop(shop.Id, shop.Owner, name, shop.Products);
    }

    private static EconomyShop UpdateProduct(
        EconomyShop shop,
        CommerceItemId productId,
        Func<CommerceItem, CommerceItem> update)
    {
        ArgumentNullException.ThrowIfNull(shop);
        if (productId.Value == Guid.Empty)
            throw new ArgumentException("A product identifier is required.", nameof(productId));

        var index = FindProductIndex(shop, productId);
        if (index < 0)
            throw new KeyNotFoundException($"Product '{productId.Value}' does not exist in shop '{shop.Id}'.");

        var products = shop.Products.ToArray();
        products[index] = update(products[index]);
        return CreateSnapshot(shop, products);
    }

    private static int FindProductIndex(EconomyShop shop, CommerceItemId productId)
    {
        for (var index = 0; index < shop.Products.Count; index++)
        {
            if (shop.Products[index].Id == productId)
                return index;
        }

        return -1;
    }

    private static CommerceItem Copy(
        CommerceItem product,
        string? name = null,
        string? description = null,
        string? category = null,
        IReadOnlyList<string>? tags = null,
        IReadOnlyList<CommerceMediaReference>? media = null,
        CommerceCatalogEntryState? catalogState = null,
        IReadOnlyList<CommerceVariant>? variants = null,
        bool replaceDescription = false,
        bool replaceCategory = false,
        bool replaceTags = false,
        bool replaceMedia = false,
        bool replaceVariants = false) =>
        new(
            product.Id,
            product.Seller,
            name ?? product.Name,
            product.Price,
            product.ExternalReference,
            product.MicroBundleReference,
            product.Kind,
            replaceVariants ? variants : product.Variants,
            replaceDescription ? description : product.Description,
            replaceCategory ? category : product.Category,
            replaceTags ? tags : product.Tags,
            replaceMedia ? media : product.Media,
            catalogState ?? product.CatalogState);

    private static EconomyShop CreateSnapshot(EconomyShop shop, IEnumerable<CommerceItem> products) =>
        new(shop.Id, shop.Owner, shop.Name, products.ToArray());
}
