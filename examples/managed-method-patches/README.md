# Method patches

This standalone trusted hook changes the dealer policy and winning payouts of
SDK-created local Blackjack tables. It also decorates text sent through the
author bubble method. Select this DLL alongside a Mod that uses these services.

```sh
dotnet build examples/managed-method-patches/MethodPatchesMod.csproj -c Release
```

Implement `IWorkshopMethodPatches` on the same class as `IWorkshopMod` and
declare the `patches` capability. The host calls `Before`, `Replace` and `After`
in dependency order. A `Before` result supplies a complete arguments object.
A `Replace` result supplies a complete result object and skips the original
method. An `After` result replaces the current result. Return
`WorkshopMethodOutcome.Pass` to keep the current value. `Set` serializes object
property names as snake_case.

The supported method names and schemas are available through `patches.catalog`.
`patches.status` explains rejected patches for the requesting Mod. A failed or
invalid patch keeps the preceding valid value and withdraws that method stage
for the current instance. Reload creates a new instance. Disabling the package
withdraws its patches and any dependent package's patches.

Current methods are `blackjack.dealer_should_hit.v1`,
`blackjack.hand_payout.v1` and `workshop.bubble_text.v1`. They operate on
detached JSON values. The host retains the real scene and transaction objects.
The Blackjack methods affect the local tables created by `games.start`.
