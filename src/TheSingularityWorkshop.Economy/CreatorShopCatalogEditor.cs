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

        var index = -1;
        for (var i = 0; i < shop.Products.Count; i++)
        {
            if (shop.Products[i].Id == product.Id)
            {
                index = i;
                break;
            }
        }

        if (index < 0)
            throw new KeyNotFoundException($"Product '{product.Id.Value}' does not exist in shop '{shop.Id}'.");

        var products = shop.Products.ToArray();
        products[index] = product;
        return CreateSnapshot(shop, products);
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

    private static EconomyShop CreateSnapshot(EconomyShop shop, IEnumerable<CommerceItem> products) =>
        new(shop.Id, shop.Owner, shop.Name, products.ToArray());
}
