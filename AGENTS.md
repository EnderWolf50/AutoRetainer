# AutoRetainer Taiwan API 13 branch

`api13` keeps PunishXIV/AutoRetainer at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- A Taiwan game-text entry goes beside the existing entries of its array, never in place of one, so every other client keeps matching as upstream does. Take the text from the Taiwan client's own sheets (the record names the row), not from a conversion of the Simplified Chinese entry.
- Keep `CustomCS` false in `AutoRetainer/AutoRetainer.csproj`. The plugin then uses the `FFXIVClientStructs.dll` of the Dalamud it loads in; the bundled `FFXIVClientStructs` submodule has signatures the Taiwan executable lacks.
