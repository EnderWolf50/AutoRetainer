# AutoRetainer Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/PunishXIV/AutoRetainer> (remote `upstream`, default branch `master`). The fork <https://github.com/EnderWolf50/AutoRetainer> is remote `origin`, and `api13` is its default branch.
- Base: `d3b69f6909bacbd072b851158cf9911b4914a666` ("Update", 2025-12-17). No tag on it; the nearest tag below it is `4.5.2.6`, which lags the project's own version. At this commit `AutoRetainer/AutoRetainer.csproj` targets `net9.0-windows7.0` with `DalamudPackager` 2.1.13 and `Version` 4.5.4.13, and `AutoRetainer/AutoRetainer.json` declares `DalamudApiLevel` 13.
- Evidence: the next first-parent upstream commit, `4728af59c3c152f9be1ba05229347428ae1e7851` ("7.4", 2025-12-17), has the base as its first parent. It moves the target framework to `net10.0-windows7.0`, `DalamudApiLevel` to 14 and `Version` to 4.5.5.0, and bumps every submodule.
- Submodules at the base: `AutoRetainerAPI` `5a518736b2435f3cbc10d6ed6695f2d1b07ff195`, `ECommons` `01dbae99f2e3ecd9537867fb76e06d61d55b27d2`, `ECommons.FileWriter` `3509b662f4effb21cbad4166cfebf8ce98b1ebb5`, `FFXIVClientStructs` `0769d1f180f859688f47a7a99610e9ce10da946c` (not built: `CustomCS` is false), `NightmareUI` `e51ecfa5a05bd262fd13166baf4e60dcf6cb9609`, `NightmareUI.OtterGuiWrapper` `71ec3ba9be2e0eb84d9a4ad0d203b5a2c875fde7`, `OtterGui` `3ea61642a05403fb2b64032112ff674b387825b3`, `PunishLib` `72b5be8f8b49164283dc094623b3a830cad026c2`. All are unchanged on this branch.
- Other remotes compared:
  - `reference`, <https://github.com/cycleapple/AutoRetainer> branch `api13-tw`: merge base `1e4e6b6ff6c5e9f5964cdff816fc0411e510c8e9` (tag `4.5.1.12`, 2025-08-15), 21 commits (19 first-parent) below this base. Its 9 commits translate the interface, bump `Version` (to 4.5.1.30), and correct three game-text entries in `AutoRetainer/Lang.cs`. Only those three corrections are taken.
  - Upstream's own Taiwan branches: `tw13` (3 commits from 2026-07-31 on `f04642ff`, the base's first parent) and `tw` (on `d3ff6fb`, 2025-07-30, including PR #158 "Fix game text matching for TW/CN clients"). They corroborate the game-text changes below. Neither is the base: `tw13` also bumps every submodule and drops `LogInPartialText`, and `tw` is an older revision.

## Changes

- Localize the Multi Mode region lock duration field, session expiry in the window title and the status overlay's image-loading messages with the existing `tw` catalog. The remaining P2 display rows are diagnostic UI.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `Bailout` (`應急處理`), `Discard Helper` (`丟棄助手`), `Voyage` (`探險`), `Multi Mode` (`多角色模式`), `Night Mode` (`夜間模式`) and `World` (`伺服器`) across `AutoRetainer/Localization/zh-TW.json` and wrapped the previously preserved `Multi Mode`, `Multi`, `MultiMode`, `Night Mode`, `Night` and `Night mode {0}` labels in `AutoRetainer.cs`, `MultiMode.cs`, `AutoRetainerWindow.cs`, `NightMode.cs`, `LoginOverlay.cs`, `RetainerListOverlay.cs` and `UIUtils.cs` (`Loc.Label` where the label is an ImGui ID).
- Translate the sort-order names (`RetainersVisualOrder`, `DeployablesVisualOrder`) drawn by `UIUtils.DrawSortableEnumList` in Settings → User Interface: `UIUtils.OrderName` maps each value to a `Loc.T` literal (`Ventures` 僱員探險, `Inventory Slots` 背包格數, `World` 伺服器, `DataCenter` DC, `Ceruleum` 青磷水量, `Repair Kits` 魔導機械修理材料), and the add-entry selectable keeps the English as its ImGui ID. Outside `tw` the text is exactly `ToStringEx()`; the saved order lists stay English.
- Translation breakage fix (2026-12-01, item 7): changed the settings-tree translations for `Multi Mode/Deployables` (`多角色模式/飛空艇與潛水艇`) and `Deployables` (`飛空艇與潛水艇`) in `docs/zh-TW-inventory.tsv` and `AutoRetainer/Localization/zh-TW.json` so neither adds an extra `/` folder level in the settings tree.

- `Loc.Label` (from the shared template) gives the Region Lock `hours...` field its upstream English label and ID; the earlier unconditional `###hours...` suffix had changed the English ID.

Each Taiwan entry was checked against the Taiwan client's sheets, read with the Taiwan Dalamud's Lumina from the installed game data (game version 2026.11.05.0000.0000).

- `AutoRetainer/Lang.cs`: `QuickExploration` gains `自由尋寶委託（需要2枚探險幣）` (custom/000/CmnDefRetainerCall_00010 row 402). Without it the quick venture is never selected on the Taiwan client. From the reference fork, commit `0747a7f`.
- `AutoRetainer/Lang.cs`: `EnterWorkshop` gains `移動到公會工坊` (custom/001/CmnDefHousingPersonalRoomEntrance_00178 row 11). Without it the house-entry task never moves into the company workshop. From the reference fork, commit `9ec26a1`.
- `AutoRetainer/Lang.cs`: `WorkshopRepairConfirm` gains `要修理下列組件嗎` (Addon row 6587). Without it vessel repairs are never confirmed. From the reference fork, commit `9ec26a1`.
- `AutoRetainer/Lang.cs`: `UnableToVisitWorld` gains `由於正前往`, the start of LogMessage row 5800 `由於正前往DC遊玩，無法操作。`. Without it multi mode is not stopped when a character cannot log in while visiting another data center. Found in the base; the same prefix is in upstream branch `tw`.
- `AutoRetainer/AutoRetainer.cs`: the venture-assignment toast prefixes gain `向僱員下達了` (LogMessage row 4330). Without it `VentureBeginsAt` is never recorded. Found in the base; the same prefix is in upstream branch `tw`.
- `AutoRetainer/Scheduler/Tasks/TaskRecursivelyBuyFuel.cs`: the purchase-confirmation keywords gain `桶裝青磷水`, the Taiwan name of item 10155. Without it the recursive ceruleum purchase never answers its Yes/No dialog. Found in the base; upstream branch `tw` reads the same name from the Item sheet.
- Traditional Chinese (Taiwan) interface: `AutoRetainer/Loc.cs` (copied from `scripts/zh_tw/template/Loc.cs`) shows the catalog `AutoRetainer/Localization/zh-TW.json` (embedded in `AutoRetainer/AutoRetainer.csproj`) only while Dalamud's `UiLanguage` is `tw`, and the English text otherwise; `AutoRetainer/AutoRetainer.cs` calls `Loc.Init` in the constructor and `Loc.Dispose` on dispose. The P0 and P1 literals of 85 source files go through `Loc.T`/`Loc.F` (main window, settings tree, overlays, planners, chat and toast messages, `/autoretainer` help); debug and developer UI (P2) stays English. The manifest `Punchline` and `Description` in `AutoRetainer/AutoRetainer.json` are written in Chinese in place. The record of every string, its state and its game-term source is `docs/zh-TW-inventory.tsv`. Settings tree labels and window titles are built once when their window is created, so they follow a language switch after the plugin reloads. Strings drawn inside the submodules (`ECommons`, `NightmareUI`, `NightmareUI.OtterGuiWrapper`, `OtterGui`, `PunishLib`) stay English.

Every other entry stays as upstream has it, so other clients match as before.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`, which overrides the hard-coded path in every project. The repository has no NuGet lock file, so restore is not locked.

Build command, run from the repository root after `git submodule update --init --recursive`:

```bash
dotnet restore AutoRetainer/AutoRetainer.csproj "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build AutoRetainer/AutoRetainer.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `d81f8c60b7e980a9fd504e3ae12f4a3083604315`. The commit that adds this record and `AGENTS.md` changes no source, so its source is identical to that commit.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 4.5.4.13 (the base's `Version`, unchanged).
- Package: `AutoRetainer/bin/Release/AutoRetainer/latest.zip`.
- `latest.zip` SHA-256: `240bcf4f42d7d146f2f9ea07dc675f3846d7df2259c2cba83a8497649454baf3`.

Signature scan of the checkout against the Taiwan `ffxiv_dx11.exe`: 1966 patterns, 99 missing, none outside `FFXIVClientStructs`. All 13 `ECommons` and 9 `AutoRetainer` patterns match. The missing ones are test fixtures in `FFXIVClientStructs/InteropGenerator.Tests` and 7 functions in the bundled `FFXIVClientStructs` copy, which the plugin does not build or initialize.

## Runtime verification

- Interface gap check: with Dalamud set to `tw`, open Multi Mode → Region Lock and check the duration label and main window session expiry. Check the status overlay's loading label if it appears. Switch to English and check the same labels.
- Kept-English decisions check: with Dalamud set to `tw`, verify the main window, login overlay, retainer list overlay, Night Mode experiment tab, Troubleshooting tab, and Bailout/Voyage notifications show 多角色模式, 夜間模式, 應急處理, 丟棄助手, 探險 and 伺服器; switch to English and verify the original English returns.
- Sort-order names check: with Dalamud set to `tw`, open Settings → User Interface, open the retainer and deployable sort-order "Add Entries..." combos and add an entry: the combo items and the list rows show Chinese, and the saved order still applies. Switch to English: both show `Inventory Slots`, `Region JP` and so on as upstream.
- Breakage fix check: with Dalamud set to `tw`, open AutoRetainer settings and confirm `飛空艇與潛水艇` is a top-level entry (not a `飛空艇` folder) and `多角色模式` → `飛空艇與潛水艇` is a direct child of `多角色模式` matching the English tree depth.

Confirmed in game: none.

Pending in the Taiwan client:

- Load and reload AutoRetainer.
- Interface language: with Dalamud's language set to Traditional Chinese (`tw`), the main window, the settings tree, the overlays and the chat messages show Chinese; after switching Dalamud to English and reloading the plugin, they show the original English.
- Retainer ventures: assigning a quick venture and a planned venture at the summoning bell, and the recorded venture start time.
- Deployables: entering the company workshop from the house, vessel repair confirmation, redeploying, and the recursive ceruleum purchase.
- Multi mode: relogging between characters, and stopping on the data center travel error.
- Grand Company delivery and inventory cleanup (discard, sell lists).
- Fixed memory offsets the plugin defines itself, which the signature scan does not cover: `AutoRetainer/Internal/AirshipExplorationInputData.cs`, `AirshipExplorationInputData2.cs`, `AirshipExplorationInputData3.cs`, `AutoRetainer/Modules/GcHandin/GCExpertEntry.cs`, the agent offsets in `AutoRetainer/Helpers/Utils.cs` (`FCPoints`, `+ 256`) and `AutoRetainer/Internal/InventoryManagement/InventorySpaceManager.cs` (`+ 40`), the addon offset in `AutoRetainer/Modules/GcHandin/AutoGCHandin.cs` (`+ 648`), and the `[FieldOffset]` structs in `ECommons/ECommons/Automation/Chat.cs`, `Automation/UIInput/AtkEvent.cs` and `Hooks/ActionEffectTypes/EffectHeader.cs`. The reference fork changed none of them.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `4728af5`; the base is its first parent, so no newer first-parent upstream revision stays on API 13. Upstream branches `tw13` and `tw` are API 13 but carry submodule bumps and behaviour changes; take a change from them, or from a later upstream fix, only as a reviewed cherry-pick shown to build against the Taiwan Dalamud and to pass the signature scan. Re-check any new game-text entry against the Taiwan client's sheets. Keep the base above when rebuilding or distributing this branch.
