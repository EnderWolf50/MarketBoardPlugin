# MarketBoardPlugin Taiwan API 13 branch

`api13` keeps fmauNeko/MarketBoardPlugin at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Keep Taiwan Region 8 (`WorldDCGroupType` row `151`, `陸行鳥`) live `Tc*` worlds included in `MarketBoardWindow` even though `World.IsPublic` is `false` in the Taiwan game data, while excluding `TcTest*` and internal test rows.
- Keep `WorldDCGroupType.Region` `8` mapped to Universalis region `"繁中服"` and resolve Cross-DC listing data centers by `MarketDataListing.WorldId` first (falling back to a non-zero `DataCenter` name lookup) so Taiwan world `4033` (`巴哈姆特`) does not collide with unused row `1160` (`Unknown`).
- Do not add, remove, or change features, and do not translate the interface on this branch.
