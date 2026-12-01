# MarketBoardPlugin Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/fmauNeko/MarketBoardPlugin> (remote `upstream`, default branch `main`). Fork: <https://github.com/EnderWolf50/MarketBoardPlugin> (remote `origin`, default branch `api13`).
- Base: `42e09c973366a934e91aa9d2a3977e9ce274c4fa` ("Merge tag '1.11.0' into develop", 2025-08-07). Its second parent is tag `1.11.0` (`6ee22ef827f88e08ba03cf4434dd79ade54dcdb4`, 2025-08-07) with an identical tree. At this commit `MarketBoardPlugin/MarketBoardPlugin.csproj` uses `Dalamud.NET.Sdk/13.0.0`, `net9.0-windows`, `AssemblyVersion`/`FileVersion`/`Version` `1.11.0`, and lockfile restore (`MarketBoardPlugin/packages.lock.json`).
- Evidence: the next upstream commit moving off API 13 is `ded95525554214f126428e164b2eaf51aa13fd69` ("✨ update to API 14, fix all warnings, init AGENTS.md", 2025-12-17), whose first parent is `42e09c973366a934e91aa9d2a3977e9ce274c4fa`. It moves `Dalamud.NET.Sdk` from `13.0.0` to `14.0.0`.
- Submodules: none.
- Other remotes compared: `reference` (`cycleapple/MarketBoardPlugin`, branch `api13-tw`), which sits at `6ee22ef827f88e08ba03cf4434dd79ade54dcdb4` (upstream tag `1.11.0`, `AssemblyVersion` `1.11.0.0`) with zero fork-only commits.

## Changes

- Use one percent sign in the Taiwan Traditional Chinese listings heading. Localize the configuration and shopping-list window titles with their original identifiers.
- Traditional Chinese kept-English decisions and World glossary (2026-12-01): rendered `Cross-DC {0}` as `跨資料中心 {0}` and `Cross-World {0}` as `跨伺服器 {0}` at the world selector combo draw site (`MarketBoardWindow.cs` via `FormatWorldLabel`, keeping stable ImGui IDs and English fallback) and changed the shopping-list `World` column (`MarketBoardShoppingListWindow.cs`) to `伺服器` in `MarketBoardPlugin/Localization/zh-TW.json`.
- `MarketBoardPlugin/GUI/MarketBoardWindow.cs`: add `IsPublicWorld(World)` so Taiwan Region 8 (`WorldDCGroupType` row `151`, `陸行鳥`) live `Tc*` worlds (`4028` `伊弗利特`, `4029` `迦樓羅`, `4030` `利維坦`, `4031` `鳳凰`, `4032` `奧汀`, `4033` `巴哈姆特`, `4034` `拉姆`, `4035` `泰坦`) are populated despite `World.IsPublic == false` in the Taiwan client's `World` sheet, while still excluding `TcTest1`–`TcTest3` (`4000`–`4002`) and internal test worlds (`4020`–`4024`). Without this, `worldList` omits all individual Taiwan worlds and leaves `selectedWorld = -1` under default config, causing `RefreshMarketData()` to throw `ArgumentOutOfRangeException`. Also map `WorldDCGroupType.Region` `8` to `"繁中服"` (matching Universalis `/api/v2/data-centers`) so Cross-DC requests succeed instead of hitting `https://universalis.app/api/v2//<itemId>` (HTTP 404). Behavior on all non-Taiwan regions is unchanged.
- `MarketBoardPlugin/Models/Universalis/MarketDataListing.cs` and `MarketBoardPlugin/GUI/MarketBoardWindow.cs`: deserialize Universalis `worldID` onto `MarketDataListing.WorldId` and resolve Cross-DC listing data center names via `GetDcNameFromWorld(uint worldId, string worldName)` (looking up `World` by `RowId` first, falling back to `w.DataCenter.RowId != 0 && w.Name.ExtractText() == worldName`). In the Taiwan `World` sheet, unused row `1160` (`DataCenter = 0`, `Unknown`) shares the name `巴哈姆特` with live Taiwan world `4033` (`DataCenter = 151`, `陸行鳥`), so the upstream name-only lookup displayed `巴哈姆特 @ Unknown`.
- `AGENTS.md` and `docs/TW_API13_CHANGES.md`: branch invariants and Taiwan API 13 maintenance record.
- Added Traditional Chinese (Taiwan) interface localization in the three `GUI/MarketBoard*Window.cs` files and `MBPlugin.cs`. The project embeds a 60-entry `Localization/zh-TW.json` catalog, audited in `docs/zh-TW-inventory.tsv`, which `Loc.cs` uses when Dalamud reports `UiLanguage == "tw"` and falls back to English for other languages. The manifest `Description` and `Punchline` are hard-coded in Traditional Chinese.

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. Pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore MarketBoardPlugin/MarketBoardPlugin.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build MarketBoardPlugin/MarketBoardPlugin.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `d631d335a7bff1961de0ec550ae7523159043594` (the subsequent docs commit adds only `AGENTS.md` and `docs/TW_API13_CHANGES.md`; plugin source is identical to `d631d335a`):

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.11.0.0.
- Package: `MarketBoardPlugin/bin/Release/MarketBoardPlugin/latest.zip`.
- `latest.zip` SHA-256: `c985923d6087dd1637e516aa14e94faf5c578487a8c44f731e3747391872ce90`.
- Signature scan against the Taiwan `ffxiv_dx11.exe`: 0 patterns (0 distinct), 0 missing.

Ad-hoc focused verification (outside checkout, against the Taiwan game `sqpack`, the compiled Release `MarketBoardPlugin.dll`, and live Universalis API v2 responses):

- Confirmed `MarketBoardWindow.IsPublicWorld` selects exactly the 8 live Taiwan worlds (`4028`–`4035`) on DC `151` and preserves global DC filtering (`Elemental`: 8, `Shadow`: 0).
- Confirmed live Universalis API v2 queries for `繁中服`, `陸行鳥`, and `伊弗利特` return HTTP 200 and deserialize cleanly into `MarketDataResponse` with populated `MarketDataListing.WorldId` on Cross-DC and Cross-World listings.
- Confirmed `GetDcNameFromWorld` resolves Taiwan `巴哈姆特` (`4033`) to `陸行鳥` both by `WorldId` and via the non-zero `DataCenter` name fallback.

## Runtime verification

Confirmed in game: none.

Pending in the Taiwan client:

- Load and reload `MarketBoardPlugin` and open `/pmb`.
- Verify the world selector defaults to the player's current Taiwan world (marked with the home-world icon), lists all 8 Taiwan worlds (`伊弗利特`–`泰坦`), and fetches listings/history for single-world, Cross-World (`陸行鳥`), and Cross-DC (`繁中服`) modes.
- Verify Cross-DC listings from `巴哈姆特` display `@ 陸行鳥` rather than `@ Unknown`.
- Verify Traditional Chinese item and world names render properly with the custom NNBSP merged font handle.
- Verify context menu "Search in Market Board" on `GrandCompanySupplyList` (which uses a hard-coded offset `AgentGrandCompanySupply + 0x54` not mapped in `FFXIVClientStructs`; `AgentGatheringNote + 0xA0` matches `ContextMenuItemId` in the Taiwan API 13 `FFXIVClientStructs`).
- Verify hovered-item watch, shopping list, favorites, history, and charts tabs in game.
- With Dalamud language set to `tw`, open `/pmb` and verify the market, settings and shopping list content, charts, context menu, and command help appear in Traditional Chinese. Switch Dalamud to English and verify those strings display in English.

- Pending in game: Open Market Data in tw and check that the listings heading shows 5%. Open the configuration and shopping-list windows and check their titles. Switch to English and reload to verify the upstream heading and titles.
- Kept-English decisions: with Dalamud language `tw`, check the world selector dropdown shows `跨資料中心` and `跨伺服器`, and the shopping list column header shows `伺服器`; switch to English and verify `Cross-DC`, `Cross-World`, and `World` return.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `ded95525554214f126428e164b2eaf51aa13fd69`; the base `42e09c973366a934e91aa9d2a3977e9ce274c4fa` is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually only after verifying API 13 and Taiwan client compatibility. Keep the Taiwan Region 8 world/region and world-ID DC lookup fixes above when rebasing or rebuilding this branch.
