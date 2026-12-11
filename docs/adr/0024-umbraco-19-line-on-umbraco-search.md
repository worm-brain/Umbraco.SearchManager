# ADR 0024: The Umbraco 19 line is one package built on Umbraco Search

- Status: Accepted
- Date: 2026-12-11
- Issue: worm-brain/planning#100 (Build SearchManager's Umbraco 19 line on Umbraco Search)
- Amends: ADR 0010, ADR 0017, ADR 0022

## Context

Umbraco 19 (released 2026-12-10, short-term support, `net11.0`) removes the built-in Examine
integration and makes Umbraco Search part of Umbraco: an Examine 4 provider with the indexes
`Umb_PublishedContent`, `Umb_Content`, `Umb_Media` and `Umb_Members`, and its own Search items under
Settings. The package standard (planning#94) gives every package a 19 line on `net11.0`. Jack chose
option 1 of planning#100: one 19.x package with a reduced scope.

## Findings (verified 2026-12-11 against the restored 19.0.0 packages and `@umbraco-cms/backoffice` 19.0.0)

- `Umbraco.Cms.Examine.Lucene` and `Umbraco.Cms.Search.BackOffice` have no 19.x.
  `Umbraco.Cms.Search.Core` 19.0.0 still exists but is thin; `Umbraco.Cms.Search.Provider.Examine`
  19.0.0 is a dependency of `Umbraco.Cms` 19.0.0 and brings Examine 4.0.1.
- The Umbraco Search types the adapter uses moved, unchanged in shape, from `Umbraco.Cms.Search.Core.*`
  to `Umbraco.Cms.Core.Search.*` (`ISearcher`, `IIndexer`, `IIndexerResolver`, `ISearcherResolver`,
  `IndexOptions`, `ContentIndexRegistration`, the filter, sorter and facet models, `IndexMetadata`,
  `HealthStatus`), `Constants.FieldNames` to `Umbraco.Cms.Core.Constants.Search.FieldNames`, and the
  rebuild notifications to `Umbraco.Cms.Core.Notifications`. The provider's types
  (`IActiveIndexManager`, `IExamineIndexer`, `ExamineSearchProviderSettings`) keep their namespaces.
- `ISearcher.SearchAsync` and `IIndexer.GetMetadataAsync` gained a `CancellationToken` (required on
  `GetMetadataAsync`).
- `IIndexDiagnosticsFactory`, `IIndexRebuilder`, `IIndexPopulator`, `IUmbracoIndex`,
  `Constants.UmbracoIndexes` and `UmbracoExamineFieldNames` are gone. Examine 4's `LuceneIndex`
  implements `IIndexStats` (document count, field names); `CommitCount` is obsolete.
- The backoffice keeps the `searchIndexDetailBox` extension type and the `search-index` entity type
  (`Umb.Workspace.SearchIndex`), so the Search Manager box on the index page works unchanged. Core's
  menu item is labelled "Search"; Search Manager's is "Search Manager".
- A 19 site seeds the sample content with Umbraco Search running without the cache-sync stall seen on
  17/18 SQLite sites (Umbraco issue 23940).

## Decision

- **One package on 19.** On 19, `Umbraco.Community.SearchManager` leaves out the core Examine sources
  (`ExamineIndexSource`, `ExamineExploreSource`, `ExamineNodePresenceSource`,
  `ExamineFieldStatisticsSource`, `ExamineAnalyzerSource`) and `Features/Rebuilds/External` (ADR 0022)
  through `Compile Remove`, references `Umbraco.Cms.Search.Provider.Examine` instead of
  `Umbraco.Cms.Examine.Lucene`, and compiles the adapter project's sources in. The adapter project
  is neither built nor packed on 19 (`SkipOn19.targets`), and `Umbraco.Community.SearchManager.Core`
  ships as on 17/18. The 17/18 lines keep their two-package model (ADR 0010) unchanged.
- **Per-major names, not per-file `#if`.** The adapter names Umbraco Search types through global
  aliases in `UmbracoSearchTypes.V17.cs` (17/18) and `UmbracoSearchTypes.V19.cs`. Names that clash
  with Examine, Lucene or Search Manager types get a prefixed alias (`UmbracoSearcher`,
  `SearchDocument`, `SearchFilter`). On 19 the aliases are global in the main package too, so a new
  alias must not reuse a name the main package uses. The two calls whose signatures differ go
  through `UmbracoSearchApi` (`.V17.cs` / `.V19.cs`), which forwards the cancellation token on 19.
- **Index diagnostics on 19** come from the adapter's own `IIndexDiagnosticsFactory`
  (`IndexDiagnostics.V19.cs`), built on `IIndexStats`, with the metadata keys `DefaultAnalyzer` and
  `LuceneDirectory`. `SearchManagerComposer.AddCoreExamineSources` and
  `UmbracoSearchManagerComposer.AddIndexDiagnostics` are the per-major registration pairs.
- **`HideCoreExamineDashboard` does nothing on 19**: Umbraco 19 has no Examine Management dashboard.
  The setting and `GET /settings` keep their shape so one client serves every major; excluding the
  missing aliases is harmless.
- **Separate menu item stays.** Search Manager keeps its own Settings menu item on 19 rather than
  contributing workspace views to `Umb.Workspace.SearchIndex` (open question in planning#100,
  conservative choice). **No plain Examine source on 19** for indexes a site registers directly with
  Examine (the other open question): out of scope until someone asks.
- **Samples and tests.** One 19 sample site, `SearchManager.Site19` (Umbraco Search is built in). The
  core-Examine tests in `Api.Tests` run on 17/18 only; `UmbracoSearch.Tests` runs on every major,
  against the main package on 19. The 19 e2e site runs the `*.umbraco-search.spec.ts` specs only.

## Consequences

- On 19 the package is an Umbraco Search companion, not a dashboard replacement: no core Examine
  indexes, no recording of rebuilds started outside Search Manager (Umbraco Search announces its own
  through notifications, which the adapter already records), and no `ProductIndex` /
  failing-populator samples.
- A site that registers plain Examine indexes on 19 does not see them in Search Manager.
- The adapter folder is shared source for two packages. A change there must build on every major.
