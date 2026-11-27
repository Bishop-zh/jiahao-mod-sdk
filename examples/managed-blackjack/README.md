# Blackjack soft 17 example

`Soft17Mod` makes the dealer hit a soft 17, a hand such as ace and six. The default practice table stands on soft 17.

Build the project from the repository root:

```sh
dotnet build examples/managed-blackjack/Soft17Mod.csproj -c Release
```

A plugin DLL can be up to 4 MiB and must contain exactly one public, concrete `IBlackjackRulesMod` implementation with a public parameterless constructor. The loader accepts a standalone DLL. The host provides the shared SDK assembly.

## Try the example on macOS

Use a compatible Jiahao development build with the trusted Blackjack practice table. From the SDK repository root, replace the application path with the location of that build.

```sh
plugin="$PWD/examples/managed-blackjack/bin/Release/net8.0/Jiahao.Example.Soft17Mod.dll"
digest="$(shasum -a 256 "$plugin" | cut -d ' ' -f1)"
open -n /path/to/Jiahao.app --args -- --trusted-blackjack-lab "--plugin=$plugin" "--sha256=$digest" --seed=819
```

Stand on the first hand. With the plugin enabled, the dealer draws to 22. Add `--no-trusted-code` for a run with the default rules, where the dealer stands at 17.

Plugin code runs with the game's process privileges. Load code you trust. The SHA-256 identifies the exact DLL you chose and must be recalculated after rebuilding.
