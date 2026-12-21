# Visitor collectible market API

**Status: implemented process-local simulated sale primitive.** This is an Economy transaction boundary, not a visitor passport, inventory service, durable market, or real-money exchange.

## Ownership

- Bunnies owns the rabbit simulation and the optional return-visit activity.
- The trusted Experience host owns session validation, award authorization, physical pickup, inventory custody, and whether the visitor is actually entitled to offer an item.
- Economy owns the stable economic item, source provenance, authored simulated-currency quote, market reserve, one-time sale settlement, and canonical receipt.
- Singularity City owns where the market appears and which implemented local offerings can consume the resulting fictional balance.
- StoryBuilder owns the narrative reveal and continuity.

A browser-local visit count may reveal an invitation. It must not authorize an award, establish item ownership, or authorize a ledger mutation. The host must validate the award before calling `RegisterCollectible`. This API deliberately accepts a host-validated award record; it does not authenticate the caller or validate a passport.

## Contract

`VisitorCollectibleProvenance` records:
- A stable award-event ID (the Bunnies conversion's `CollectibleId` is suitable); it is not a visitor identity.
- Stable source Experience and activity keys.
- The full immutable 40-character source commit SHA.
- The award timestamp.
- Optional source instance/entity IDs, world revision, and simulation tick. These preserve Bunnies' world-event provenance without copying its visitor-session identifier into Economy.

For the current Bunnies conversion shape, the host maps:
- `CollectibleId` → `AwardId`
- `WorldId` → `SourceInstanceId`
- `SourceRabbitId` → `SourceEntityId`
- `SourceWorldRevision` and `SourceSimulationTick` → their matching provenance fields
- The Bunnies source repository's immutable commit SHA → `SourceRevision`

The host separately resolves the authorized visitor session to an Economy seller entity and registered account. Do not copy `OwnerVisitorId` into the economic provenance record.

`VisitorCollectibleMarket` is configured with an existing `SimulationLedger`, a registered marketplace account, marketplace owner identity, and one simulated currency. The market account must belong to that marketplace and use the configured currency.

Register one active `CommerceItem` with:
- The visitor's seller entity and matching seller ledger account.
- A fixed positive `SimulatedAmount` quote in the market currency.
- One unique provenance award.

The market registers exactly one unit through the existing `SimulationPurchaseBook`. Selling makes the marketplace the buyer and the visitor the seller. One balanced ledger posting debits the market reserve and credits the visitor. The receipt includes the item, source provenance, purchase receipt, and canonical ledger receipt.

## Integrity behavior

- One award ID cannot be listed as two items in the same market.
- One item is available for one sale.
- The marketplace must have sufficient simulated funds; an empty reserve rejects the sale without consuming the item.
- Exact operation retries replay the same sale and ledger receipts without paying twice.
- Reusing an operation ID for a different request is rejected by the underlying purchase book / ledger.
- Seller-account ownership and currency are checked before listing.
- The quote is authored simulation policy, not a real-world valuation, exchange rate, redemption promise, or cash-out path.

## Maturity and limitations

The ledger and purchase book are process-local and volatile. This API does not provide durable inventory custody, cross-process idempotency, distributed transactions, user authentication, profiles, or cross-device continuity. It does not create a second wallet or ledger. A host must reconcile physical custody with the sale through its own trusted inventory boundary; Economy's sale receipt alone does not move a 3D object or prove that pickup occurred.

The first fictional keepsake may be named **Lucky Warren Token** or **Rabbit's Foot** in the scene. It is a simulated collectible, not a real-world animal product or redeemable asset.
