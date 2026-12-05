using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CreatorShopCatalogEditorListingTests
{
    [Fact]
    public void FocusedListingEditsPreserveCanonicalIdentityPricingAndVariants()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var mediaId = Guid.NewGuid();
        var original = new CommerceItem(
            productId,
            owner,
            "Original shirt",
            new Money(28.50m, "USD"),
            new Uri("https://creator.example/shirt"),
            "bundle:shirt",
            CommerceProductKind.Physical,
            new[] { new CommerceVariant(variantId, productId, "SHIRT-M") },
            "Original description",
            "Apparel",
            new[] { "original" },
            new[] { new CommerceMediaReference(mediaId, new Uri("https://creator.example/shirt.webp"), "image/webp", "Shirt") },
            CommerceCatalogEntryState.Draft);
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { original });

        var renamed = CreatorShopCatalogEditor.RenameProduct(shop, productId, "Studio shirt");
        var described = CreatorShopCatalogEditor.SetDescription(renamed, productId, "Printed locally");
        var categorized = CreatorShopCatalogEditor.SetCategory(described, productId, "Clothing");
        var tagged = CreatorShopCatalogEditor.SetTags(categorized, productId, new[] { "cotton", "studio" });
        var media = new CommerceMediaReference(Guid.NewGuid(), new Uri("https://creator.example/new.webp"), "image/webp", "New image");
        var imaged = CreatorShopCatalogEditor.SetMedia(tagged, productId, new[] { media });
        var active = CreatorShopCatalogEditor.SetCatalogState(imaged, productId, CommerceCatalogEntryState.Active);

        var edited = Assert.Single(active.Products);
        Assert.Equal(productId, edited.Id);
        Assert.Equal(owner, edited.Seller);
        Assert.Equal(new Money(28.50m, "USD"), edited.Price);
        Assert.Equal(original.ExternalReference, edited.ExternalReference);
        Assert.Equal(original.MicroBundleReference, edited.MicroBundleReference);
        Assert.Equal(CommerceProductKind.Physical, edited.Kind);
        Assert.Equal(variantId, Assert.Single(edited.Variants).Id);
        Assert.Equal("Studio shirt", edited.Name);
        Assert.Equal("Printed locally", edited.Description);
        Assert.Equal("Clothing", edited.Category);
        Assert.Equal(new[] { "cotton", "studio" }, edited.Tags);
        Assert.Equal(media.Id, Assert.Single(edited.Media).Id);
        Assert.Equal(CommerceCatalogEntryState.Active, edited.CatalogState);

        // Every edit is immutable: the original shop and original product remain unchanged.
        Assert.Same(original, Assert.Single(shop.Products));
        Assert.Equal("Original shirt", original.Name);
        Assert.Equal("Original description", original.Description);
        Assert.Equal(CommerceCatalogEntryState.Draft, original.CatalogState);
    }

    [Fact]
    public void ListingEditsCanClearOptionalFieldsAndCollections()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var product = new CommerceItem(
            productId,
            owner,
            "Print",
            new Money(10m, "USD"),
            description: "Description",
            category: "Art",
            tags: new[] { "print" },
            media: new[] { new CommerceMediaReference(Guid.NewGuid(), new Uri("https://creator.example/print.webp")) });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });

        var result = CreatorShopCatalogEditor.SetDescription(shop, productId, null);
        result = CreatorShopCatalogEditor.SetCategory(result, productId, null);
        result = CreatorShopCatalogEditor.SetTags(result, productId, null);
        result = CreatorShopCatalogEditor.SetMedia(result, productId, null);
        var edited = Assert.Single(result.Products);

        Assert.Null(edited.Description);
        Assert.Null(edited.Category);
        Assert.Empty(edited.Tags);
        Assert.Empty(edited.Media);
    }

    [Fact]
    public void ListingEditsRejectInvalidValuesAndUnknownProductIds()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[]
        {
            new CommerceItem(productId, owner, "Print", new Money(10m, "USD"))
        });
        var missingId = CommerceItemId.New();

        Assert.Throws<ArgumentException>(() => CreatorShopCatalogEditor.RenameProduct(shop, productId, " "));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreatorShopCatalogEditor.SetCatalogState(shop, productId, (CommerceCatalogEntryState)999));
        Assert.Throws<KeyNotFoundException>(() => CreatorShopCatalogEditor.SetDescription(shop, missingId, "Missing"));
        Assert.Throws<ArgumentException>(() =>
            CreatorShopCatalogEditor.SetTags(shop, productId, new[] { "limited", "LIMITED" }));
    }
}
