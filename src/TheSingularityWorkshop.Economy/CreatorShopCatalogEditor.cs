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
        bool replaceDescription = false,
        bool replaceCategory = false,
        bool replaceTags = false,
        bool replaceMedia = false) =>
        new(
            product.Id,
            product.Seller,
            name ?? product.Name,
            product.Price,
            product.ExternalReference,
            product.MicroBundleReference,
            product.Kind,
            product.Variants,
            replaceDescription ? description : product.Description,
            replaceCategory ? category : product.Category,
            replaceTags ? tags : product.Tags,
            replaceMedia ? media : product.Media,
            catalogState ?? product.CatalogState);

    private static EconomyShop CreateSnapshot(EconomyShop shop, IEnumerable<CommerceItem> products) =>
        new(shop.Id, shop.Owner, shop.Name, products.ToArray());
}
