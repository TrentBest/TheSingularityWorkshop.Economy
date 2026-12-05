using System.Text.Json.Nodes;
using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CreatorShopCatalogTests
{
    [Fact]
    public void ExportIsDeterministicAcrossProductVariantAndOptionInsertionOrder()
    {
        var owner = EconomyEntityId.New();
        var firstId = CommerceItemId.New();
        var secondId = CommerceItemId.New();
        var firstVariant = new CommerceVariant(Guid.NewGuid(), firstId, "TEE-M", new Dictionary<string, string>
        {
            ["Size"] = "Medium",
            ["Color"] = "Black"
        });
        var secondVariant = new CommerceVariant(Guid.NewGuid(), firstId, "TEE-L", new Dictionary<string, string>
        {
            ["Color"] = "Black",
            ["Size"] = "Large"
        });
        var first = new CommerceItem(firstId, owner, "Shirt", new Money(25m, "USD"),
            kind: CommerceProductKind.Physical, variants: new[] { secondVariant, firstVariant });
        var second = new CommerceItem(secondId, owner, "Digital guide", new Money(4m, "USD"),
            kind: CommerceProductKind.Digital);
        var left = new EconomyShop(Guid.NewGuid(), owner, "Creator shop", new[] { first, second });
        var right = new EconomyShop(left.Id, owner, "Creator shop", new[] { second, new CommerceItem(
            firstId, owner, "Shirt", new Money(25m, "USD"),
            kind: CommerceProductKind.Physical, variants: new[] { firstVariant, secondVariant }) });

        Assert.Equal(CreatorShopCatalog.Export(left), CreatorShopCatalog.Export(right));
    }

    [Fact]
    public void ExportImportRoundTripPreservesShopProductAndVariantIdentities()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var product = new CommerceItem(
            productId,
            owner,
            "Workshop shirt",
            new Money(24.50m, "USD"),
            new Uri("https://example.test/shirt"),
            "bundle:shirt",
            CommerceProductKind.Physical,
            new[]
            {
                new CommerceVariant(variantId, productId, "TSHIRT-BLK-M",
                    new Dictionary<string, string> { ["Color"] = "Black", ["Size"] = "Medium" })
            });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Creator shop", new[] { product });

        var imported = CreatorShopCatalog.Import(CreatorShopCatalog.Export(shop));

        Assert.Equal(shop.Id, imported.Id);
        Assert.Equal(shop.Owner, imported.Owner);
        Assert.Equal(shop.Name, imported.Name);
        var importedProduct = Assert.Single(imported.Products);
        Assert.Equal(product.Id, importedProduct.Id);
        Assert.Equal(product.Seller, importedProduct.Seller);
        Assert.Equal(product.Kind, importedProduct.Kind);
        Assert.Equal(product.Price, importedProduct.Price);
        Assert.Equal(product.ExternalReference, importedProduct.ExternalReference);
        Assert.Equal(product.MicroBundleReference, importedProduct.MicroBundleReference);
        var importedVariant = Assert.Single(importedProduct.Variants);
        Assert.Equal(variantId, importedVariant.Id);
        Assert.Equal("TSHIRT-BLK-M", importedVariant.SellerSku);
        Assert.Equal("Black", importedVariant.Options["Color"]);
        Assert.Equal("Medium", importedVariant.Options["Size"]);
    }

    [Fact]
    public void EditedVariantSkuAndOptionsSurviveCatalogExportImport()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var original = new CommerceVariant(
            variantId,
            productId,
            "TEE-BLK-M",
            new Dictionary<string, string> { ["Color"] = "Black", ["Size"] = "Medium" });
        var product = new CommerceItem(
            productId, owner, "Workshop tee", new Money(28m, "USD"),
            kind: CommerceProductKind.Physical, variants: new[] { original });
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Studio", new[] { product });

        var edited = CreatorShopCatalogEditor.SetVariantSku(shop, productId, variantId, "TEE-BLK-L");
        edited = CreatorShopCatalogEditor.SetVariantOptions(
            edited, productId, variantId,
            new Dictionary<string, string> { ["Color"] = "Black", ["Size"] = "Large" });

        var imported = CreatorShopCatalog.Import(CreatorShopCatalog.Export(edited));
        var importedProduct = Assert.Single(imported.Products);
        var importedVariant = Assert.Single(importedProduct.Variants);

        Assert.Equal(productId, importedProduct.Id);
        Assert.Equal(product.Price, importedProduct.Price);
        Assert.Equal(variantId, importedVariant.Id);
        Assert.Equal(productId, importedVariant.ProductId);
        Assert.Equal("TEE-BLK-L", importedVariant.SellerSku);
        Assert.Equal("Black", importedVariant.Options["Color"]);
        Assert.Equal("Large", importedVariant.Options["Size"]);
        Assert.Equal("TEE-BLK-M", Assert.Single(product.Variants).SellerSku);
        Assert.Equal("Medium", Assert.Single(product.Variants).Options["Size"]);
    }

    [Fact]
    public void ImportingIdenticalCatalogIntoExistingShopIsIdempotent()
    {
        var owner = EconomyEntityId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Shop", new[]
        {
            new CommerceItem(CommerceItemId.New(), owner, "Print", new Money(12m, "USD"),
                kind: CommerceProductKind.Physical)
        });

        var result = CreatorShopCatalog.Import(CreatorShopCatalog.Export(shop), shop);

        Assert.Same(shop, result);
    }

    [Fact]
    public void ImportRejectsConflictingContentForExistingShopIdentity()
    {
        var owner = EconomyEntityId.New();
        var shopId = Guid.NewGuid();
        var existing = new EconomyShop(shopId, owner, "Shop", new[]
        {
            new CommerceItem(CommerceItemId.New(), owner, "Original", new Money(12m, "USD"))
        });
        var conflicting = new EconomyShop(shopId, owner, "Shop", new[]
        {
            new CommerceItem(CommerceItemId.New(), owner, "Replacement", new Money(12m, "USD"))
        });

        Assert.Throws<InvalidOperationException>(() =>
            CreatorShopCatalog.Import(CreatorShopCatalog.Export(conflicting), existing));
    }

    [Fact]
    public void ImportRejectsDifferentExistingShopIdentity()
    {
        var owner = EconomyEntityId.New();
        var imported = new EconomyShop(Guid.NewGuid(), owner, "Shop", Array.Empty<CommerceItem>());
        var existing = new EconomyShop(Guid.NewGuid(), owner, "Shop", Array.Empty<CommerceItem>());

        Assert.Throws<InvalidOperationException>(() =>
            CreatorShopCatalog.Import(CreatorShopCatalog.Export(imported), existing));
    }

    [Fact]
    public void ImportRejectsUnsupportedSchemaIdentifierAndVersion()
    {
        var shop = new EconomyShop(Guid.NewGuid(), EconomyEntityId.New(), "Shop", Array.Empty<CommerceItem>());
        var json = CreatorShopCatalog.Export(shop);
        var wrongSchema = JsonNode.Parse(json)!;
        wrongSchema["schema"] = "urn:other:catalog";
        var wrongVersion = JsonNode.Parse(json)!;
        wrongVersion["schemaVersion"] = CreatorShopCatalog.CurrentSchemaVersion + 1;

        Assert.Throws<NotSupportedException>(() => CreatorShopCatalog.Import(wrongSchema.ToJsonString()));
        Assert.Throws<NotSupportedException>(() => CreatorShopCatalog.Import(wrongVersion.ToJsonString()));
    }

    [Fact]
    public void ImportRejectsProductWhoseSellerDoesNotMatchShopOwner()
    {
        var shop = new EconomyShop(Guid.NewGuid(), EconomyEntityId.New(), "Shop", Array.Empty<CommerceItem>());
        var json = JsonNode.Parse(CreatorShopCatalog.Export(shop))!;
        json["shop"]!["products"] = new JsonArray
        {
            new JsonObject
            {
                ["id"] = Guid.NewGuid(),
                ["sellerId"] = Guid.NewGuid(),
                ["name"] = "Forged seller item",
                ["priceAmount"] = 1,
                ["priceCurrency"] = "USD",
                ["kind"] = (int)CommerceProductKind.Physical,
                ["variants"] = new JsonArray()
            }
        };

        Assert.Throws<ArgumentException>(() => CreatorShopCatalog.Import(json.ToJsonString()));
    }

    [Fact]
    public void ImportAcceptsEarlierVersionOneCatalogWithoutOptionalVariantOrListingFields()
    {
        var owner = EconomyEntityId.New();
        var productId = CommerceItemId.New();
        var shop = new EconomyShop(Guid.NewGuid(), owner, "Legacy shop", new[]
        {
            new CommerceItem(productId, owner, "Legacy item", new Money(7m, "USD"))
        });
        var json = JsonNode.Parse(CreatorShopCatalog.Export(shop))!;
        var product = json["shop"]!["products"]![0]!.AsObject();
        product.Remove("variants");
        product.Remove("description");
        product.Remove("category");
        product.Remove("tags");
        product.Remove("media");
        product.Remove("catalogState");

        var imported = CreatorShopCatalog.Import(json.ToJsonString());
        var result = Assert.Single(imported.Products);

        Assert.Equal(productId, result.Id);
        Assert.Empty(result.Variants);
        Assert.Null(result.Description);
        Assert.Null(result.Category);
        Assert.Empty(result.Tags);
        Assert.Empty(result.Media);
        Assert.Equal(CommerceCatalogEntryState.Unspecified, result.CatalogState);
    }

    [Fact]
    public void ImportRejectsMalformedAndEmptyDocuments()
    {
        Assert.Throws<ArgumentException>(() => CreatorShopCatalog.Import(" "));
        Assert.Throws<System.Text.Json.JsonException>(() => CreatorShopCatalog.Import("{}"));
        Assert.Throws<System.Text.Json.JsonException>(() => CreatorShopCatalog.Import("{"));
    }
}
