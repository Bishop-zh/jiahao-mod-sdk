# Jiahao Mod SDK

The C# author kit for Jiahao, maintained by OddLemonStudio.

This preview lets authors change one rule in the offline Blackjack practice table. Implement `IBlackjackRulesMod` and return a `BlackjackRules` value with your preferred dealer behavior on soft 17. The game reads the rule at the start of each round.

## Build

Install the .NET 8 SDK or a newer .NET SDK with .NET 8 targeting support. From the repository root, run:

```sh
dotnet build examples/managed-blackjack/Soft17Mod.csproj -c Release
```

The build produces the SDK at `sdk/bin/Release/net8.0/Jiahao.ModSdk.dll` and the example plugin at `examples/managed-blackjack/bin/Release/net8.0/Jiahao.Example.Soft17Mod.dll`.

For a new mod, copy the example project or reference `Jiahao.ModSdk.dll` from a .NET 8 class library. The game supplies the SDK assembly at runtime. Package the compiled plugin DLL on its own.

## Example

The [Soft 17 example](examples/managed-blackjack/README.md) shows the plugin contract and how to try it with a compatible Jiahao development build. This preview uses explicit local loading of trusted code.
