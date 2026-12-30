using TheSingularityWorkshop.Economy;
using Xunit;

namespace TheSingularityWorkshop.Economy.Tests;

public sealed class CommerceOfferTests
{
    private static CommerceItem CreateItem()
    {
        var itemId = new CommerceItemId(Guid.Parse("81000000-0000-0000-0000-000000000001"));
        var seller = new EconomyEntityId(Guid.Parse("82000000-0000-0000-0000-000000000001"));
        var variant = new CommerceVariant(
            Guid.Parse("83000000-0000-0000-0000-000000000001"), itemId, "BACH-63540");
        return new CommerceItem(itemId, seller, "Bachmann CSX #9704 MOW",
            new Money(0m, "USD"), kind: CommerceProductKind.Physical,
            variants: new[] { variant }, catalogState: CommerceCatalogEntryState.Active);
    }

    [Fact]
    public void MissingPriceIsNotAZeroPriceAndCannotBePurchasable()
    {
        var offer = new CommerceOffer(Guid.NewGuid(), CreateItem(), state: CommerceOfferState.Available);

        Assert.Null(offer.Price);
        Assert.False(offer.IsPurchasable);
    }

    [Fact]
    public void AvailableOfferWithPositiveQuoteIsPurchasable()
    {
        var offer = new CommerceOffer(Guid.NewGuid(), CreateItem(),
            price: new Money(24.99m, "USD"), state: CommerceOfferState.Available);

        Assert.True(offer.IsPurchasable);
        Assert.Equal(24.99m, offer.Price!.Value.Amount);
        Assert.Equal("USD", offer.Price.Value.Currency);
    }

    [Theory]
    [InlineData(CommerceOfferState.Draft)]
    [InlineData(CommerceOfferState.Suspended)]
    [InlineData(CommerceOfferState.Withdrawn)]
    public void NonAvailableOfferCannotBePurchasable(CommerceOfferState state)
    {
        var offer = new CommerceOffer(Guid.NewGuid(), CreateItem(),
            price: new Money(24.99m, "USD"), state: state);

        Assert.False(offer.IsPurchasable);
    }

    [Fact]
    public void VariantMustBelongToOfferedProduct()
    {
        var item = CreateItem();

        Assert.Throws<ArgumentException>(() => new CommerceOffer(
            Guid.NewGuid(), item, Guid.NewGuid(), new Money(24.99m, "USD"),
            CommerceOfferState.Available));
    }

    [Fact]
    public void ConfiguredOfferPriceMustBePositive()
    {
        Assert.Throws<ArgumentException>(() => new CommerceOffer(
            Guid.NewGuid(), CreateItem(), price: new Money(0m, "USD"),
            state: CommerceOfferState.Available));
    }
}
