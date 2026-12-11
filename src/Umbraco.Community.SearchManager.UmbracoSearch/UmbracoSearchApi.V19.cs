#if UMBRACO_19
namespace Umbraco.Community.SearchManager.UmbracoSearch;

internal static partial class UmbracoSearchApi
{
    // Umbraco 19 takes a cancellation token on both calls.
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
            take: take,
            cancellationToken: cancellationToken
        );

    internal static partial Task<IndexMetadata> GetMetadataAsync(
        IIndexer indexer,
        string indexAlias,
        CancellationToken cancellationToken
    ) => indexer.GetMetadataAsync(indexAlias, cancellationToken);
}
#endif
