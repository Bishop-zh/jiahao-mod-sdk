# Managed dice game

Build from the repository root:

```sh
dotnet build examples/managed-dice-game/DiceGameMod.csproj -c Release
```

Output: `bin/Release/net8.0/Jiahao.Example.DiceGameMod.dll` within this directory.
Plugin ID: `dice_game`. Implements only `Jiahao.ModSdk.IWorkshopMod`.

`mode_start` resets round and score, shows the five-roll challenge, starts a
five-second hint timer and a 10 Hz canvas marker. Selecting `roll` adds one die,
updates score and progress, and ends after five rolls. A new best score is
returned through `save_set`; saved data is read from the host event snapshot.

The mode seeds its .NET random generator from `mode_start`. The `random_seed`
field is an invariant signed Int32 string. Missing or invalid seeds use zero.
Each roll advances the generator once, so presentation timers and refreshes
leave the replay sequence unchanged.
Runtime round/score reset on `mode_start`; `best` survives via host storage.
The plugin makes no game-engine, filesystem, or network calls.
