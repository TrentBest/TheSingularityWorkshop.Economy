using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CreatorShopCatalogEditorTests
{
    [Fact]
    public void AddProductReturnsNewSnapshotAndPreservesExistingIdentities()
    {
        var owner = EconomyEntityId.New();
        var existing = Product(owner, "Original");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Creator shop", new[] { existing });
        var added = Product(owner, "New print");

        var edited = CreatorShopCatalogEditor.AddProduct(shop, added);

        Assert.NotSame(shop, edited);
        Assert.Equal(shop.Id, edited.Id);
        Assert.Equal(shop.Owner, edited.Owner);
        Assert.Equal(new[] { existing.Id, added.Id }, edited.Products.Select(product => product.Id));
        Assert.Single(shop.Products);
        Assert.Same(existing, shop.Products[0]);
    }

    [Fact]
    public void AddProductRejectsDuplicateIdentity()
    {
        var owner = EconomyEntityId.New();
        var product = Product(owner, "Original");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", new[] { product });

        Assert.Throws<InvalidOperationException>(() =>
            CreatorShopCatalogEditor.AddProduct(shop, Product(owner, "Duplicate", product.Id)));
    }

    [Fact]
    public void ReplaceProductPreservesStableIdentityAndPosition()
    {
        var owner = EconomyEntityId.New();
        var first = Product(owner, "First");
        var second = Product(owner, "Old title");
        var third = Product(owner, "Third");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", new[] { first, second, third });
        var replacement = new CommerceItem(second.Id, owner, "New title", new Money(29m, "USD"),
            kind: CommerceProductKind.Physical);

        var edited = CreatorShopCatalogEditor.ReplaceProduct(shop, replacement);

        Assert.Equal(new[] { first.Id, second.Id, third.Id }, edited.Products.Select(product => product.Id));
        Assert.Equal("New title", edited.Products[1].Name);
        Assert.Equal("Old title", shop.Products[1].Name);
    }

    [Fact]
    public void ReplaceProductRejectsUnknownIdentity()
    {
        var owner = EconomyEntityId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", Array.Empty<CommerceItem>());

        Assert.Throws<KeyNotFoundException>(() =>
            CreatorShopCatalogEditor.ReplaceProduct(shop, Product(owner, "Missing")));
    }

    [Fact]
    public void ReplaceProductRejectsSellerOutsideShopOwnership()
    {
        var owner = EconomyEntityId.New();
        var product = Product(owner, "Original");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", new[] { product });
        var replacement = Product(EconomyEntityId.New(), "Replacement", product.Id);

        Assert.Throws<ArgumentException>(() => CreatorShopCatalogEditor.ReplaceProduct(shop, replacement));
    }

    [Fact]
    public void RemoveProductReturnsNewSnapshotAndLeavesOriginalUnchanged()
    {
        var owner = EconomyEntityId.New();
        var first = Product(owner, "First");
        var removed = Product(owner, "Remove me");
        var last = Product(owner, "Last");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", new[] { first, removed, last });

        var edited = CreatorShopCatalogEditor.RemoveProduct(shop, removed.Id);

        Assert.Equal(new[] { first.Id, last.Id }, edited.Products.Select(product => product.Id));
        Assert.Equal(3, shop.Products.Count);
        Assert.Equal(shop.Id, edited.Id);
    }

    [Fact]
    public void RemoveProductRejectsUnknownIdentity()
    {
        var owner = EconomyEntityId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", Array.Empty<CommerceItem>());

        Assert.Throws<KeyNotFoundException>(() =>
            CreatorShopCatalogEditor.RemoveProduct(shop, CommerceItemId.New()));
    }

    [Fact]
    public void RenameShopPreservesShopOwnerAndProductIdentities()
    {
        var owner = EconomyEntityId.New();
        var product = Product(owner, "Print");
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Old name", new[] { product });

        var renamed = CreatorShopCatalogEditor.RenameShop(shop, "New name");

        Assert.Equal(shop.Id, renamed.Id);
        Assert.Equal(shop.Owner, renamed.Owner);
        Assert.Equal("New name", renamed.Name);
        Assert.Equal(product.Id, Assert.Single(renamed.Products).Id);
        Assert.Equal("Old name", shop.Name);
    }

    [Fact]
    public void EditedCatalogCanBeExportedAndImportedWithoutChangingIdentity()
    {
        var owner = EconomyEntityId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", Array.Empty<CommerceItem>());
        var product = Product(owner, "Digital guide", kind: CommerceProductKind.Digital);
        var edited = CreatorShopCatalogEditor.AddProduct(shop, product);

        var imported = CreatorShopCatalog.Import(CreatorShopCatalog.Export(edited));

        Assert.Equal(edited.Id, imported.Id);
        Assert.Equal(product.Id, Assert.Single(imported.Products).Id);
        Assert.Equal(CommerceProductKind.Digital, imported.Products[0].Kind);
    }

    private static CommerceItem Product(
        EconomyEntityId owner,
        string name,
        CommerceItemId? id = null,
        CommerceProductKind kind = CommerceProductKind.Unspecified) =>
        new(id ?? CommerceItemId.New(), owner, name, new Money(12m, "USD"), kind: kind);
}
