using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CreatorShopCatalogEditorVariantTests
{
    [Fact]
    public void VariantEditsPreserveProductAndVariantIdentityAndPriorSnapshots()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var originalVariant = new CommerceVariant(
            variantId,
            productId,
            "TEE-BLK-M",
            new Dictionary<string, string> { ["Color"] = "Black", ["Size"] = "Medium" });
        var product = new CommerceItem(
            productId,
            owner,
            "Workshop tee",
            new Money(28m, "USD"),
            new Uri("https://creator.example/tee"),
            "bundle:tee",
            CommerceProductKind.Physical,
            new[] { originalVariant },
            "Heavy cotton",
            "Apparel",
            new[] { "cotton" });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });

        var renamedSku = CreatorShopCatalogEditor.SetVariantSku(shop, productId, variantId, "TEE-BLK-M2");
        var changedOptions = CreatorShopCatalogEditor.SetVariantOptions(
            renamedSku,
            productId,
            variantId,
            new Dictionary<string, string> { ["Color"] = "Black", ["Size"] = "Large" });

        var editedProduct = Assert.Single(changedOptions.Products);
        var editedVariant = Assert.Single(editedProduct.Variants);
        Assert.Equal(productId, editedProduct.Id);
        Assert.Equal(product.Price, editedProduct.Price);
        Assert.Equal(product.Seller, editedProduct.Seller);
        Assert.Equal(product.ExternalReference, editedProduct.ExternalReference);
        Assert.Equal(product.MicroBundleReference, editedProduct.MicroBundleReference);
        Assert.Equal(CommerceProductKind.Physical, editedProduct.Kind);
        Assert.Equal(variantId, editedVariant.Id);
        Assert.Equal(productId, editedVariant.ProductId);
        Assert.Equal("TEE-BLK-M2", editedVariant.SellerSku);
        Assert.Equal("Large", editedVariant.Options["Size"]);

        Assert.Same(product, Assert.Single(shop.Products));
        Assert.Equal("TEE-BLK-M", Assert.Single(product.Variants).SellerSku);
        Assert.Equal("Medium", Assert.Single(product.Variants).Options["Size"]);
    }

    [Fact]
    public void AddReplaceAndRemoveVariantAreImmutableAndIdentityScoped()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var existing = new CommerceVariant(Guid.NewGuid(), productId, "TEE-M");
        var product = new CommerceItem(
            productId, owner, "Tee", new Money(20m, "USD"), variants: new[] { existing });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });

        var added = new CommerceVariant(Guid.NewGuid(), productId, "TEE-L");
        var withAdded = CreatorShopCatalogEditor.AddVariant(shop, productId, added);
        Assert.Equal(2, Assert.Single(withAdded.Products).Variants.Count);
        Assert.Single(Assert.Single(shop.Products).Variants);

        var replacement = new CommerceVariant(added.Id, productId, "TEE-XL",
            new Dictionary<string, string> { ["Size"] = "XL" });
        var replaced = CreatorShopCatalogEditor.ReplaceVariant(withAdded, productId, added.Id, replacement);
        var found = Assert.Single(Assert.Single(replaced.Products).Variants.Where(v => v.Id == added.Id));
        Assert.Equal("TEE-XL", found.SellerSku);
        Assert.Equal("XL", found.Options["Size"]);

        var removed = CreatorShopCatalogEditor.RemoveVariant(replaced, productId, existing.Id);
        Assert.Equal(added.Id, Assert.Single(Assert.Single(removed.Products).Variants).Id);
        Assert.Equal(2, Assert.Single(replaced.Products).Variants.Count);
    }

    [Fact]
    public void VariantEditsRejectDuplicateIdsSkusAndUnknownOrMismatchedVariants()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var existing = new CommerceVariant(Guid.NewGuid(), productId, "TEE-M");
        var product = new CommerceItem(
            productId, owner, "Tee", new Money(20m, "USD"), variants: new[] { existing });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });
        var unknownId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() =>
            CreatorShopCatalogEditor.AddVariant(shop, productId,
                new CommerceVariant(existing.Id, productId, "TEE-L")));
        Assert.Throws<ArgumentException>(() =>
            CreatorShopCatalogEditor.AddVariant(shop, productId,
                new CommerceVariant(Guid.NewGuid(), CommerceItemId.New(), "TEE-L")));
        Assert.Throws<ArgumentException>(() =>
            CreatorShopCatalogEditor.ReplaceVariant(shop, productId, existing.Id,
                new CommerceVariant(unknownId, productId, "TEE-L")));
        Assert.Throws<KeyNotFoundException>(() =>
            CreatorShopCatalogEditor.SetVariantSku(shop, productId, unknownId, "TEE-L"));
        Assert.Throws<KeyNotFoundException>(() =>
            CreatorShopCatalogEditor.RemoveVariant(shop, productId, unknownId));
        Assert.Throws<ArgumentException>(() =>
            CreatorShopCatalogEditor.SetVariantSku(shop, productId, existing.Id, " "));
        Assert.Throws<ArgumentException>(() =>
            CreatorShopCatalogEditor.SetVariantSku(
                CreatorShopCatalogEditor.AddVariant(shop, productId,
                    new CommerceVariant(Guid.NewGuid(), productId, "TEE-L")),
                productId,
                existing.Id,
                "tee-l"));
    }
}
