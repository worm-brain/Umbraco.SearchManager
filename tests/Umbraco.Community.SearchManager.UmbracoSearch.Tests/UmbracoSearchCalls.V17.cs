#if UMBRACO_17 || UMBRACO_18
namespace Umbraco.Community.SearchManager.UmbracoSearch.Tests;

internal static partial class UmbracoSearchCalls
{
    // Umbraco Search 17 and 18: no cancellation token.
    internal static partial Task<IndexMetadata> GetMetadataAsync(IIndexer indexer, string alias) =>
        indexer.GetMetadataAsync(alias);

    internal static partial Task<SearchResult> SearchAsync(
        UmbracoSearcher searcher,
        string indexAlias,
        string? query,
        IEnumerable<SearchFilter>? filters,
        IEnumerable<Facet>? facets,
        IEnumerable<Sorter>? sorters,
        string? culture,
        string? segment,
        AccessContext? accessContext,
        int skip,
        int take,
        int maxSuggestions
    ) =>
        searcher.SearchAsync(
            indexAlias,
            query,
            filters,
            facets,
            sorters,
            culture,
            segment,
            accessContext,
            skip,
            take,
            maxSuggestions
        );
}
#endif
