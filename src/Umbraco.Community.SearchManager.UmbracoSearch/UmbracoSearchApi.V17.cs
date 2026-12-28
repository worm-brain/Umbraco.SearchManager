#if UMBRACO_17 || UMBRACO_18
namespace Umbraco.Community.SearchManager.UmbracoSearch;

internal static partial class UmbracoSearchApi
{
    // Umbraco Search 17 and 18 take no cancellation token.
    internal static partial Task<SearchResult> SearchAsync(
        UmbracoSearcher searcher,
        string indexAlias,
        string? query,
        IEnumerable<SearchFilter>? filters,
        IEnumerable<Sorter>? sorters,
        string? culture,
        int skip,
        int take,
        CancellationToken cancellationToken
    ) =>
        searcher.SearchAsync(
            indexAlias,
            query: query,
            filters: filters,
            facets: null,
            sorters: sorters,
            culture: culture,
            segment: null,
            accessContext: AccessContext.BypassProtection(),
            skip: skip,
            take: take
        );

    internal static partial Task<IndexMetadata> GetMetadataAsync(
        IIndexer indexer,
        string indexAlias,
        CancellationToken cancellationToken
    ) => indexer.GetMetadataAsync(indexAlias);
}
#endif
