# AllaganItemSearch Taiwan API 13 maintenance

## Lineage

- Upstream is [Critical-Impact/AllaganItemSearch](https://github.com/Critical-Impact/AllaganItemSearch), remote `upstream`.
- The base is untagged commit `b98604801961ef29bcd514ce10c03783ee3eabbd` (“API13”, 2025-08-09). [The base project](https://github.com/Critical-Impact/AllaganItemSearch/blob/b98604801961ef29bcd514ce10c03783ee3eabbd/AllaganItemSearch/AllaganItemSearch.csproj) uses `Dalamud.NET.Sdk/13.0.0` and `DalamudPackager` 13.0.0.
- The next upstream first-parent revision is `da8b71f4314e71753e8fd26fee8c01f6e902c36a` (“1.2.0.0”, 2025-12-22). Its project diff raises the SDK to 14.0.1 while retaining packager 13.0.0. The branch uses its immediate parent. [API 14 transition](https://github.com/Critical-Impact/AllaganItemSearch/commit/da8b71f4314e71753e8fd26fee8c01f6e902c36a)
- The compared reference was `cycleapple/AllaganItemSearch` at `reference/api13-tw`, with the same merge base. [Reference comparison](https://github.com/cycleapple/AllaganItemSearch/compare/b98604801961ef29bcd514ce10c03783ee3eabbd...ec56178ea99a14a22b87b9706124c83296371341)

## Changes

None. The branch is the upstream base unchanged apart from these maintenance docs.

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

## Rebase policy

Keep the base at the first parent of the API 14 transition. Review later upstream fixes individually for Taiwan game 7.3 and API 13, then rebuild and rerun the signature scan for any ported fix.
