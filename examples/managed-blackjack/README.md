# Trusted local Blackjack mod example

This P0 example compiles outside the game assembly and changes the existing
Blackjack dealer rule to hit on soft 17. It references only the public SDK and
.NET, without Godot or game implementation types.

From the repository root:

```sh
dotnet build examples/managed-blackjack/Soft17Mod.csproj -c Release
```

The plugin is `examples/managed-blackjack/bin/Release/net8.0/Jiahao.Example.Soft17Mod.dll`.
The author SDK is `sdk/bin/Release/net8.0/Jiahao.ModSdk.dll`. Authors can copy
that SDK to an independent project and replace the sample's `ProjectReference`
with an ordinary assembly `Reference` and `HintPath` to the copied SDK. Do not
bundle a private SDK version with the plugin: the host supplies the shared SDK.

A plugin DLL must contain exactly one public, concrete `IBlackjackRulesMod`
implementation with a public parameterless constructor. Return a `BlackjackRules`
snapshot from `GetBlackjackRules()`. The game freezes the decision for each round.
The P0 loader accepts one standalone DLL up to 4 MiB and does not probe its folder
for extra dependencies.

Only explicitly trusted local DLLs may be enabled, using an absolute file path
and the exact SHA-256 of those bytes. Recompiling requires approving the new hash.
The loader hashes and loads the same byte buffer. An empty or mismatched hash
prevents loading. A valid hash identifies bytes; it does not establish safety.

Managed mods execute with the game's process privileges and can access files,
network, native APIs, or terminate or block the process. This is not a sandbox.
There is no Workshop download or automatic activation in this P0.

## Run the offline table

Build the sample, then compute the digest from its DLL. On macOS, use the entry
point of a matching exported app:

```sh
plugin="$PWD/examples/managed-blackjack/bin/Release/net8.0/Jiahao.Example.Soft17Mod.dll"
digest="$(shasum -a 256 "$plugin" | cut -d ' ' -f1)"
open -n /absolute/path/to/Jiahao.app --args -- --trusted-blackjack-lab "--plugin=$plugin" "--sha256=$digest" --seed=819
```

With seed 819, stand on the first hand. The S17 game ends at dealer 17 (loss).
The H17 game draws to dealer 22 (win). Add `--no-trusted-code` to rerun the
same table with default rules while disregarding the plugin selection.
