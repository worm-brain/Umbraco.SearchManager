namespace Umbraco.Community.SearchManager.UmbracoSearch.Tests;

/// <summary>
/// The substitute calls whose signatures differ between majors: Umbraco 19 added a cancellation
/// token to <c>ISearcher.SearchAsync</c> and <c>IIndexer.GetMetadataAsync</c>. Each major's body
/// (UmbracoSearchCalls.V17.cs and .V19.cs) matches any token on 19, so a test configures or checks
/// the call the same way on every major.
/// </summary>
internal static partial class UmbracoSearchCalls
{
    /// <summary>The <c>GetMetadataAsync</c> call to configure on a substitute indexer.</summary>
    /// <param name="indexer">The substitute.</param>
    /// <param name="alias">The index alias.</param>
    /// <returns>The call, for <c>Returns</c> or <c>ThrowsAsync</c>.</returns>
    internal static partial Task<IndexMetadata> GetMetadataAsync(IIndexer indexer, string alias);

    /// <summary>
    /// The <c>SearchAsync</c> call to configure or check on a substitute searcher. Pass values or
    /// argument matchers exactly as for the searcher itself.
    /// </summary>
    /// <returns>The call.</returns>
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
    );
}
