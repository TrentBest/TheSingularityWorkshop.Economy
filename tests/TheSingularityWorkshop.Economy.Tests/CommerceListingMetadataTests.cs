using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CommerceListingMetadataTests
{
    [Fact]
    public void ProductSnapshotsDescriptionCategoryTagsMediaAndLocalState()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var mediaId = Guid.NewGuid();
        var tags = new List<string> { "apparel", "limited-edition" };
        var media = new List<CommerceMediaReference>
        {
            new(mediaId, new Uri("https://cdn.example.test/tee.webp"), "image/webp", "Black workshop shirt")
        };

        var product = new CommerceItem(
            productId, owner, "Workshop shirt", new Money(28m, "USD"),
            kind: CommerceProductKind.Physical,
            description: "A creator-designed shirt.",
            category: "Apparel",
            tags: tags,
            media: media,
            catalogState: CommerceCatalogEntryState.Draft);

        tags.Add("mutated-after-construction");
        media.Clear();

        Assert.Equal("A creator-designed shirt.", product.Description);
        Assert.Equal("Apparel", product.Category);
        Assert.Equal(new[] { "apparel", "limited-edition" }, product.Tags);
        var reference = Assert.Single(product.Media);
        Assert.Equal(mediaId, reference.Id);
        Assert.Equal("image/webp", reference.MediaType);
        Assert.Equal("Black workshop shirt", reference.AltText);
        Assert.Equal(CommerceCatalogEntryState.Draft, product.CatalogState);
    }

    [Fact]
    public void CatalogExportImportRoundTripPreservesListingMetadataAndMediaIdentity()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var mediaId = Guid.NewGuid();
        var product = new CommerceItem(
            productId, owner, "Workshop print", new Money(18m, "USD"),
            kind: CommerceProductKind.Physical,
            description: "A numbered art print.",
            category: "Prints",
            tags: new[] { "art", "limited" },
            media: new[]
            {
                new CommerceMediaReference(mediaId, new Uri("https://cdn.example.test/print.png"),
                    "image/png", "Numbered art print")
            },
            catalogState: CommerceCatalogEntryState.Active);
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });

        var imported = CreatorShopCatalog.Import(CreatorShopCatalog.Export(shop));
        var result = Assert.Single(imported.Products);

        Assert.Equal(product.Description, result.Description);
        Assert.Equal(product.Category, result.Category);
        Assert.Equal(new[] { "art", "limited" }, result.Tags);
        Assert.Equal(CommerceCatalogEntryState.Active, result.CatalogState);
        var importedMedia = Assert.Single(result.Media);
        Assert.Equal(mediaId, importedMedia.Id);
        Assert.Equal(product.Media[0].Uri, importedMedia.Uri);
        Assert.Equal("Numbered art print", importedMedia.AltText);
    }

    [Fact]
    public void ListingMetadataDoesNotChangeProductIdentity()
    {
        var owner = EconomyEntityId.New();
        var id = CommerceItemId.New();
        var original = new CommerceItem(id, owner, "Original name", new Money(10m, "USD"));
        var edited = new CommerceItem(
            id, owner, "New name", new Money(12m, "USD"),
            description: "New description", category: "New category",
            tags: new[] { "new-tag" }, catalogState: CommerceCatalogEntryState.Archived);

        Assert.Equal(original.Id, edited.Id);
    }

    [Fact]
    public void RejectsDuplicateTagsAndMediaIdentities()
    {
        var owner = EconomyEntityId.New();
        var id = CommerceItemId.New();
        var mediaId = Guid.NewGuid();
        var media = new[]
        {
            new CommerceMediaReference(mediaId, new Uri("https://cdn.example.test/a.png")),
            new CommerceMediaReference(mediaId, new Uri("https://cdn.example.test/b.png"))
        };

        Assert.Throws<ArgumentException>(() => new CommerceItem(
            id, owner, "Item", new Money(1m, "USD"), tags: new[] { "Print", "print" }));
        Assert.Throws<ArgumentException>(() => new CommerceItem(
            id, owner, "Item", new Money(1m, "USD"), media: media));
    }

    [Fact]
    public void RejectsUndefinedCatalogState()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CommerceItem(
            CommerceItemId.New(), EconomyEntityId.New(), "Item", new Money(1m, "USD"),
            catalogState: (CommerceCatalogEntryState)99));
    }
}
