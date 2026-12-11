namespace Umbraco.Community.SearchManager.UmbracoSearch;

/// <summary>
/// The Umbraco Search calls whose signatures differ between majors. Umbraco 19 added a cancellation
/// token to <c>ISearcher.SearchAsync</c> and <c>IIndexer.GetMetadataAsync</c>; 17 and 18 have none.
/// Callers always pass one, and each major's body (UmbracoSearchApi.V17.cs and .V19.cs) forwards it
/// where it can (ADR 0024).
/// </summary>
internal static partial class UmbracoSearchApi
{
    /// <summary>Runs a search, bypassing public access (Search Manager is a Settings tool).</summary>
    /// <param name="searcher">The index's searcher.</param>
    /// <param name="indexAlias">The index alias.</param>
    /// <param name="query">The free-text query, or null for none.</param>
    /// <param name="filters">The filters, or null for none.</param>
    /// <param name="sorters">The sorters, or null for relevance.</param>
    /// <param name="culture">The culture, or null for invariant.</param>
    /// <param name="skip">Documents to skip.</param>
    /// <param name="take">Documents to return.</param>
    /// <param name="cancellationToken">Cancels the search on Umbraco 19; ignored on 17 and 18.</param>
    /// <returns>Umbraco Search's result.</returns>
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
    );

    /// <summary>Reads an index's metadata (document count, health and provider).</summary>
    /// <param name="indexer">The index's indexer.</param>
    /// <param name="indexAlias">The index alias.</param>
    /// <param name="cancellationToken">Cancels the read on Umbraco 19; ignored on 17 and 18.</param>
    /// <returns>The metadata.</returns>
    internal static partial Task<IndexMetadata> GetMetadataAsync(
        IIndexer indexer,
        string indexAlias,
        CancellationToken cancellationToken
    );
}
