# AllaganItemSearch Taiwan API 13 maintenance

## Lineage

- Upstream is [Critical-Impact/AllaganItemSearch](https://github.com/Critical-Impact/AllaganItemSearch), remote `upstream`.
- The base is untagged commit `b98604801961ef29bcd514ce10c03783ee3eabbd` (“API13”, 2025-08-09). [The base project](https://github.com/Critical-Impact/AllaganItemSearch/blob/b98604801961ef29bcd514ce10c03783ee3eabbd/AllaganItemSearch/AllaganItemSearch.csproj) uses `Dalamud.NET.Sdk/13.0.0` and `DalamudPackager` 13.0.0.
- The next upstream first-parent revision is `da8b71f4314e71753e8fd26fee8c01f6e902c36a` (“1.2.0.0”, 2025-12-22). Its project diff raises the SDK to 14.0.1 while retaining packager 13.0.0. The branch uses its immediate parent. [API 14 transition](https://github.com/Critical-Impact/AllaganItemSearch/commit/da8b71f4314e71753e8fd26fee8c01f6e902c36a)
- The compared reference was `cycleapple/AllaganItemSearch` at `reference/api13-tw`, with the same merge base. [Reference comparison](https://github.com/cycleapple/AllaganItemSearch/compare/b98604801961ef29bcd514ce10c03783ee3eabbd...ec56178ea99a14a22b87b9706124c83296371341)

## Changes

- Use the localized setting-category names in the configuration sidebar and retain a stable identifier for each category.
- Traditional Chinese (Taiwan) interface localization: added `AllaganItemSearch/Loc.cs` and the embedded catalog `AllaganItemSearch/Localization/zh-TW.json` (338 entries, `EmbeddedResource` in `AllaganItemSearch.csproj`), recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped the visible strings with `Loc.T`/`Loc.F`: window titles, menus and item tooltip in `Windows/`, the `/asearch` help in `Services/CommandService.cs`, the Allagan Tools chat error in `Services/ATService.cs`, filter names, help and choices in `Services/FilterService.cs` and `Filters/YesNoChoiceFilter.cs`, settings and features in `Settings/` and `Features/`, and each renderer's `SingularName` and `HelpText` in `ItemRenderers/`. `Loc.Init` runs in the plugin constructor before the host is built, and a disposable registered in the container calls `Loc.Dispose` (`HostedPlugin.Dispose` is not virtual). The catalog applies only while Dalamud's language is `tw`; filter names and renderer labels are read when the services are built, so a language switch shows fully after a plugin reload. Hard-coded: `Punchline` and `Description` in `AllaganItemSearch.json`. Renderer `DrawTooltip`, `DrawTooltipGrouped`, `GetName` and `PluralName` text stays English because the plugin never calls them; text drawn by AllaganLib (wizard and configuration widgets) and game data stays as those provide it.
- `AllaganItemSearch/AllaganItemSearchPlugin.cs`: `ConfigureServices` no longer adds `MediatorService` as a hosted service, from upstream `fad1ae3` (2.0.1, 2026-02-07, after the base), that line only. DalaMock 3.0.1 already registers it through `AsImplementedInterfaces()` when `UseMediatorService` is set, so the host started the same instance twice; only the second run's stopping token was cancelled on stop, and the first loop then waited on the disposed semaphore and logged `BackgroundService failed: Cannot access a disposed object` and a fatal `StopHost` on every unload.
- Race and sex in the item tooltip (2026-12-01): `Windows/MainWindow.cs` draws the hole of 「Only equippable by {0}」 through `RaceName`/`SexName`, a `switch` mapping each `CharacterRace` and `CharacterSex` value to `Loc.T` with the race filter's literals (`Hyur` 人族 … `AuRa` 敖龍族, `Male` 男性, `Female` 女性, Race and Addon sheets); any other value, and every value outside `tw`, prints the enum name as before. The enum stays what filters compare. Inventory and catalog keys unchanged (the filter rows already carried them).

The reference fork's two commits cover version and repository metadata (`4a2c34d` and `ec56178`, two files) and Traditional Chinese interface localization (`ec56178`, 63 files, including both metadata files). The localization includes an embedded catalog, translated manifest text, renderer labels and help, filter-label search using translated names, and ImGui identifiers for translated controls. The reference keeps the base's dependencies, game-sheet access, and Try On implementation. [Reference packaging commit](https://github.com/cycleapple/AllaganItemSearch/commit/4a2c34de323681340edf03cfb48ee87747c5e484) · [Reference localization commit](https://github.com/cycleapple/AllaganItemSearch/commit/ec56178ea99a14a22b87b9706124c83296371341)

## Build and package

From the DalamudPlugins home repository, build against the Taiwan API 13 installation in `DALAMUD_HOME`:

```powershell
python scripts/build_plugins.py AllaganItemSearch
```

Last verified build was 2026-11-29 at `b98604801961ef29bcd514ce10c03783ee3eabbd`. The source on this branch is identical to the built commit.

- Project `AllaganItemSearch/AllaganItemSearch.csproj` evaluates to `net9.0-windows` and restores from its lockfile.
- `DalamudApiLevel` is 13 in the original and staged manifests.
- The packaged DLL's `AssemblyVersion` is 1.0.0.2, from the project’s `Version` property. The original manifest matches the DLL. The reference branch tip sets `Version` to 1.0.0.4. [Upstream project](../AllaganItemSearch/AllaganItemSearch.csproj) · [Reference project](https://github.com/cycleapple/AllaganItemSearch/blob/ec56178ea99a14a22b87b9706124c83296371341/AllaganItemSearch/AllaganItemSearch.csproj)
- The staged manifest's `AssemblyVersion` is 1.0.0.201 with registry `twPatch` 1. The package is `../.local/packages/AllaganItemSearch/latest.zip`, relative to the plugin repository root. Its SHA-256 is `28fcfda407ba46fe8e639f875ed89675fd297ba17d5721c80f8c490225e7b260`.

## Runtime verification

Confirmed in game on this branch: none.

`python scripts/sigscan.py AllaganItemSearch` against the Taiwan executable on 2026-11-29 found zero source-declared byte patterns and zero missing. A source review found no custom native offsets. Try On calls the target Dalamud installation's `AgentTryon.TryOn` through FFXIVClientStructs, which the checkout's signature scan does not cover. [Try On call site](../AllaganItemSearch/Services/TryOnService.cs)

Pending in the Taiwan client:

- Load and reload the plugin. Open it with `/asearch` and search for an item by its Traditional Chinese game-data name.
- Check that category filters, acquisition and use details, and item links populate correctly from client data.
- Test Try On and Dressing Mode with equippable items against the client's fitting room.
- With Dalamud language `tw`, open `/asearch` and check the main window (menus, filter tabs, filter names, help tooltips, item tooltip), the configuration and wizard windows, and the `/asearch` help in the plugin installer show Traditional Chinese; then switch Dalamud to English, reload the plugin, and check they show English.

- Pending in game: Open the configuration window in tw and check General and Features in the sidebar. Switch to English and check both categories again.
- Pending in game (race and sex): with `tw`, hover a race- or sex-restricted item (for example a Viera-only or female-only body piece) and check the tooltip reads 「僅限維艾拉族裝備」-style text with the race or sex in Chinese; in English it reads `Only equippable by Viera` / `Female` as before.

## Rebase policy

Keep the base at the first parent of the API 14 transition. Review later upstream fixes individually for Taiwan game 7.3 and API 13, then rebuild and rerun the signature scan for any ported fix.
