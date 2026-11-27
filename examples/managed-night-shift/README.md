# Trusted local Night Shift example

Build the standalone .NET 8 author DLL from the repository root.

```sh
dotnet build examples/managed-night-shift/NightShiftMod.csproj -c Release
```

Output: `bin/Release/net8.0/Jiahao.Example.NightShiftMod.dll` relative to this directory.
The project references only the public SDK. A separate author project can replace
its `ProjectReference` with an assembly `Reference` to `Jiahao.ModSdk.dll`.

`INightShiftMod.GetNightShiftRules()` returns one copied snapshot: Mod ID
`oddlemon.night-shift`, supply `Night Shift Coffee`, price 25 tenths, UTC hours
22 through 6, and win bonus 30 tenths. Amounts use integer tenths, not whole
Dollars. The host validates this snapshot and owns work, purchase, and persistence
transactions. The DLL does not receive game objects or perform those transactions.

Enable only code you explicitly trust, with its absolute path and exact SHA-256.
This runs with the game's process privileges; hash pinning is not a sandbox.
The host loads the validated byte buffer, copies the rules, and releases its
assembly context. No additional plugin DLL dependencies are probed.

## Try the preview

Use a compatible Jiahao build that includes the Night Shift host. Build the
sample from this SDK repository, then pass its absolute path and hash to the
game executable. The following example uses a macOS exported app.

```sh
plugin="$PWD/examples/managed-night-shift/bin/Release/net8.0/Jiahao.Example.NightShiftMod.dll"
digest="$(shasum -a 256 "$plugin" | cut -d ' ' -f1)"
/absolute/path/to/Jiahao.app/Contents/MacOS/Jiahao --headless -- \
  --trusted-night-shift "--plugin=$plugin" "--sha256=$digest"
```

The game prints a `JIAHAO_NIGHT_SHIFT` JSON result. Add
`--action=buy --request=first-coffee` after `--` to buy one coffee or
`--action=work --request=first-shift --stake-tenths=100` to stake $10 during
the configured UTC shift. Each request ID is recorded once per action and Mod in
the community save. A retry with the same ID reports a duplicate transaction.

`--no-trusted-code` opens the same community save with baseline rules. Bought
coffee is visible again when the same Mod is approved. These commands use the
local community world `night-shift`.
