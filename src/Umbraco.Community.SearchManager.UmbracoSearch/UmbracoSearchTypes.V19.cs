#if UMBRACO_19

// Umbraco Search types under the names the adapter uses, for 19, where Umbraco Search is part of Umbraco
// (Umbraco.Cms.Core.Search.*). The 17 and 18 names are in UmbracoSearchTypes.V17.cs (ADR 0024).
// On 19 the main package compiles these sources, so the aliases are global there too: keep them clear of
// names the main package uses.

global using AccessContext = Umbraco.Cms.Core.Search.Querying.AccessContext;
global using ContentIndexRegistration = Umbraco.Cms.Core.Search.Configuration.ContentIndexRegistration;
global using DateTimeOffsetRangeFilter = Umbraco.Cms.Core.Search.Querying.Filtering.DateTimeOffsetRangeFilter;
global using DateTimeOffsetRangeFilterRange = Umbraco.Cms.Core.Search.Querying.Filtering.DateTimeOffsetRangeFilterRange;
global using DateTimeOffsetSorter = Umbraco.Cms.Core.Search.Querying.Sorting.DateTimeOffsetSorter;
global using DecimalExactFilter = Umbraco.Cms.Core.Search.Querying.Filtering.DecimalExactFilter;
global using DecimalRangeFilter = Umbraco.Cms.Core.Search.Querying.Filtering.DecimalRangeFilter;
global using DecimalRangeFilterRange = Umbraco.Cms.Core.Search.Querying.Filtering.DecimalRangeFilterRange;
global using Facet = Umbraco.Cms.Core.Search.Querying.Faceting.Facet;
global using HealthStatus = Umbraco.Cms.Core.Search.Indexing.HealthStatus;
global using IContentChangeStrategy = Umbraco.Cms.Core.Search.Indexing.IContentChangeStrategy;
global using IDistributedContentIndexRebuilder = Umbraco.Cms.Core.Search.Indexing.IDistributedContentIndexRebuilder;
global using IDraftContentChangeStrategy = Umbraco.Cms.Core.Search.Indexing.IDraftContentChangeStrategy;
global using IIndexDiagnostics = Umbraco.Community.SearchManager.UmbracoSearch.Indexes.IIndexDiagnostics;
global using IIndexDiagnosticsFactory = Umbraco.Community.SearchManager.UmbracoSearch.Indexes.IIndexDiagnosticsFactory;
global using IIndexer = Umbraco.Cms.Core.Search.IIndexer;
global using IIndexerResolver = Umbraco.Cms.Core.Search.IIndexerResolver;
global using IPublishedContentChangeStrategy = Umbraco.Cms.Core.Search.Indexing.IPublishedContentChangeStrategy;
global using ISearcherResolver = Umbraco.Cms.Core.Search.ISearcherResolver;
global using IndexMetadata = Umbraco.Cms.Core.Search.Indexing.IndexMetadata;
global using IndexOptions = Umbraco.Cms.Core.Search.Configuration.IndexOptions;
global using IndexRebuildCompletedNotification = Umbraco.Cms.Core.Notifications.IndexRebuildCompletedNotification;
global using IndexRebuildStartingNotification = Umbraco.Cms.Core.Notifications.IndexRebuildStartingNotification;
global using IntegerExactFilter = Umbraco.Cms.Core.Search.Querying.Filtering.IntegerExactFilter;
global using IntegerRangeFilter = Umbraco.Cms.Core.Search.Querying.Filtering.IntegerRangeFilter;
global using IntegerRangeFilterRange = Umbraco.Cms.Core.Search.Querying.Filtering.IntegerRangeFilterRange;
global using KeywordFilter = Umbraco.Cms.Core.Search.Querying.Filtering.KeywordFilter;
global using SearchDocument = Umbraco.Cms.Core.Search.Querying.Document;
global using SearchFieldNames = Umbraco.Cms.Core.Constants.Search.FieldNames;
global using SearchFilter = Umbraco.Cms.Core.Search.Querying.Filtering.Filter;
global using SearchResult = Umbraco.Cms.Core.Search.Querying.SearchResult;
global using Sorter = Umbraco.Cms.Core.Search.Querying.Sorting.Sorter;
global using TextFilter = Umbraco.Cms.Core.Search.Querying.Filtering.TextFilter;
global using UmbracoSearcher = Umbraco.Cms.Core.Search.ISearcher;

#endif
