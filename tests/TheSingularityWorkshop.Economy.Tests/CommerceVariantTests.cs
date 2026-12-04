using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CommerceVariantTests
{
    [Fact]
    public void ProductKindAndVariantIdentityAreExplicitAndIndependentOfSku()
    {
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var seller = EconomyEntityId.New();
        var variant = new CommerceVariant(
            variantId,
            productId,
            "TSHIRT-BLK-M",
            new Dictionary<string, string>
            {
                ["Color"] = "Black",
                ["Size"] = "Medium"
            });

        var product = new CommerceItem(
            productId,
            seller,
            "Workshop shirt",
            new Money(24m, "USD"),
            kind: CommerceProductKind.Physical,
            variants: new[] { variant });

        Assert.Equal(CommerceProductKind.Physical, product.Kind);
        Assert.Equal(variantId, product.Variants.Single().Id);
        Assert.Equal(productId, product.Variants.Single().ProductId);
        Assert.Equal("TSHIRT-BLK-M", product.Variants.Single().SellerSku);
        Assert.Equal("Black", product.Variants.Single().Options["Color"]);
        Assert.Equal("Medium", product.Variants.Single().Options["Size"]);
    }

    [Fact]
    public void ExistingProductConstructionRetainsUnspecifiedKindAndEmptyVariants()
    {
        var product = new CommerceItem(
            CommerceItemId.New(),
            EconomyEntityId.New(),
            "Existing catalog item",
            new Money(5m, "USD"));

        Assert.Equal(CommerceProductKind.Unspecified, product.Kind);
        Assert.Empty(product.Variants);
    }

    [Fact]
    public void VariantRequiresStableIdentityAndParentProduct()
    {
        var productId = CommerceItemId.New();

        Assert.Throws<ArgumentException>(() =>
            new CommerceVariant(Guid.Empty, productId));
        Assert.Throws<ArgumentException>(() =>
            new CommerceVariant(Guid.NewGuid(), new CommerceItemId(Guid.Empty)));
        Assert.Throws<ArgumentException>(() =>
            new CommerceVariant(Guid.NewGuid(), productId, sellerSku: " "));
    }

    [Fact]
    public void ProductRejectsVariantsOwnedByAnotherProduct()
    {
        var productId = CommerceItemId.New();
        var variant = new CommerceVariant(Guid.NewGuid(), CommerceItemId.New());

        Assert.Throws<ArgumentException>(() =>
            new CommerceItem(
                productId,
                EconomyEntityId.New(),
                "Shirt",
                new Money(20m, "USD"),
                variants: new[] { variant }));
    }

    [Fact]
    public void ProductRejectsDuplicateVariantIdsAndSellerSkus()
    {
        var productId = CommerceItemId.New();
        var variantId = Guid.NewGuid();
        var first = new CommerceVariant(variantId, productId, "SHIRT-M");
        var duplicateId = new CommerceVariant(variantId, productId, "SHIRT-L");
        var firstSku = new CommerceVariant(Guid.NewGuid(), productId, "SHIRT-M");
        var duplicateSku = new CommerceVariant(Guid.NewGuid(), productId, "shirt-m");

        Assert.Throws<ArgumentException>(() =>
            new CommerceItem(
                productId,
                EconomyEntityId.New(),
                "Shirt",
                new Money(20m, "USD"),
                variants: new[] { first, duplicateId }));
        Assert.Throws<ArgumentException>(() =>
            new CommerceItem(
                productId,
                EconomyEntityId.New(),
                "Shirt",
                new Money(20m, "USD"),
                variants: new[] { firstSku, duplicateSku }));
    }

    [Fact]
    public void VariantOptionsAreValidatedAndSnapshotted()
    {
        var productId = CommerceItemId.New();
        var options = new Dictionary<string, string>
        {
            ["Size"] = "Large"
        };
        var variant = new CommerceVariant(Guid.NewGuid(), productId, options: options);
        options["Size"] = "Small";

        Assert.Equal("Large", variant.Options["Size"]);
        Assert.Throws<ArgumentException>(() =>
            new CommerceVariant(
                Guid.NewGuid(),
                productId,
                options: new Dictionary<string, string>
                {
                    ["Color"] = "Black",
                    ["color"] = "White"
                }));
        Assert.Throws<ArgumentException>(() =>
            new CommerceVariant(
                Guid.NewGuid(),
                productId,
                options: new Dictionary<string, string> { [" "] = "Value" }));
    }

    [Fact]
    public void ProductRejectsUndefinedKind()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CommerceItem(
                CommerceItemId.New(),
                EconomyEntityId.New(),
                "Unknown kind",
                new Money(1m, "USD"),
                kind: (CommerceProductKind)999));
    }
}
