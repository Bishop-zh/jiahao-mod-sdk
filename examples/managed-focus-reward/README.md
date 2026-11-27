# Managed focus reward

Build from the repository root:

```sh
dotnet build examples/managed-focus-reward/FocusRewardMod.csproj -c Release
```

Output: `bin/Release/net8.0/Jiahao.Example.FocusRewardMod.dll` within this directory.
Plugin ID: `focus_reward`. Implements only `Jiahao.ModSdk.IWorkshopMod`.

Each third `focus_completed` event returns `play_action` with ID `celebrate` and
`show_dialogue` with ID `hello`. The trusted local preview maps those two fixed
presentation IDs. No capabilities or game mode are declared. Completion state
belongs to the plugin instance and resets when it is recreated, matching the
original example's runtime state; it does not modify saved data or wallet state.
