#if UMBRACO_19
using NSubstitute;

namespace Umbraco.Community.SearchManager.UmbracoSearch.Tests;

internal static partial class UmbracoSearchCalls
{
    // Umbraco 19: the source forwards the request's token, so any token matches.
    internal static partial Task<IndexMetadata> GetMetadataAsync(IIndexer indexer, string alias) =>
        indexer.GetMetadataAsync(alias, Arg.Any<CancellationToken>());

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
            maxSuggestions,
            Arg.Any<CancellationToken>()
        );
}
#endif
