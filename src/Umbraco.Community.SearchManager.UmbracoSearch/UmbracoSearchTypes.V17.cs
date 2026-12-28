#if UMBRACO_17 || UMBRACO_18

// Umbraco Search types under the names the adapter uses, for 17 and 18, where they live in the
// Umbraco.Cms.Search.Core package. Umbraco 19 moved the same types into Umbraco.Cms.Core under new
// namespaces (UmbracoSearchTypes.V19.cs), so the per-major difference is kept to these aliases and no
// adapter file needs an #if (ADR 0024). Search, Document and Filter names that clash with Examine, Lucene or
// Search Manager types get a prefixed alias (UmbracoSearcher, SearchDocument, SearchFilter).

global using AccessContext = Umbraco.Cms.Search.Core.Models.Searching.AccessContext;
global using ContentIndexRegistration = Umbraco.Cms.Search.Core.Models.Configuration.ContentIndexRegistration;
global using DateTimeOffsetRangeFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.DateTimeOffsetRangeFilter;
global using DateTimeOffsetRangeFilterRange = Umbraco.Cms.Search.Core.Models.Searching.Filtering.DateTimeOffsetRangeFilterRange;
global using DateTimeOffsetSorter = Umbraco.Cms.Search.Core.Models.Searching.Sorting.DateTimeOffsetSorter;
global using DecimalExactFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.DecimalExactFilter;
global using DecimalRangeFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.DecimalRangeFilter;
global using DecimalRangeFilterRange = Umbraco.Cms.Search.Core.Models.Searching.Filtering.DecimalRangeFilterRange;
global using Facet = Umbraco.Cms.Search.Core.Models.Searching.Faceting.Facet;
global using HealthStatus = Umbraco.Cms.Search.Core.Models.Indexing.HealthStatus;
global using IContentChangeStrategy = Umbraco.Cms.Search.Core.Services.ContentIndexing.IContentChangeStrategy;
global using IDistributedContentIndexRebuilder = Umbraco.Cms.Search.Core.Services.ContentIndexing.IDistributedContentIndexRebuilder;
global using IDraftContentChangeStrategy = Umbraco.Cms.Search.Core.Services.ContentIndexing.IDraftContentChangeStrategy;
global using IIndexDiagnostics = Umbraco.Cms.Infrastructure.Examine.IIndexDiagnostics;
global using IIndexDiagnosticsFactory = Umbraco.Cms.Infrastructure.Examine.IIndexDiagnosticsFactory;
global using IIndexer = Umbraco.Cms.Search.Core.Services.IIndexer;
global using IIndexerResolver = Umbraco.Cms.Search.Core.Services.IIndexerResolver;
global using IPublishedContentChangeStrategy = Umbraco.Cms.Search.Core.Services.ContentIndexing.IPublishedContentChangeStrategy;
global using ISearcherResolver = Umbraco.Cms.Search.Core.Services.ISearcherResolver;
global using IndexMetadata = Umbraco.Cms.Search.Core.Models.Indexing.IndexMetadata;
global using IndexOptions = Umbraco.Cms.Search.Core.Configuration.IndexOptions;
global using IndexRebuildCompletedNotification = Umbraco.Cms.Search.Core.Notifications.IndexRebuildCompletedNotification;
global using IndexRebuildStartingNotification = Umbraco.Cms.Search.Core.Notifications.IndexRebuildStartingNotification;
global using IntegerExactFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.IntegerExactFilter;
global using IntegerRangeFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.IntegerRangeFilter;
global using IntegerRangeFilterRange = Umbraco.Cms.Search.Core.Models.Searching.Filtering.IntegerRangeFilterRange;
global using KeywordFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.KeywordFilter;
global using SearchDocument = Umbraco.Cms.Search.Core.Models.Searching.Document;
global using SearchFieldNames = Umbraco.Cms.Search.Core.Constants.FieldNames;
global using SearchFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.Filter;
global using SearchResult = Umbraco.Cms.Search.Core.Models.Searching.SearchResult;
global using Sorter = Umbraco.Cms.Search.Core.Models.Searching.Sorting.Sorter;
global using TextFilter = Umbraco.Cms.Search.Core.Models.Searching.Filtering.TextFilter;
global using UmbracoSearcher = Umbraco.Cms.Search.Core.Services.ISearcher;

#endif
