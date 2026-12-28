#if UMBRACO_19
using Examine;
using Examine.Lucene.Providers;

namespace Umbraco.Community.SearchManager.UmbracoSearch.Indexes;

/// <summary>
/// Creates <see cref="IIndexDiagnostics"/> for the Examine provider's physical indexes. Umbraco 19 removed
/// Umbraco's <c>IIndexDiagnosticsFactory</c> with the rest of the built-in Examine integration, so on 19
/// the adapter brings its own, with the members it reads from Umbraco's on 17 and 18 (ADR 0024).
/// </summary>
internal interface IIndexDiagnosticsFactory
{
    /// <summary>Creates the diagnostics for an index.</summary>
    /// <param name="index">The physical index.</param>
    /// <returns>The index's diagnostics.</returns>
    IIndexDiagnostics Create(IIndex index);
}

/// <summary>What the adapter reads about a physical index: document count, field names and metadata.</summary>
internal interface IIndexDiagnostics
{
    /// <summary>The number of documents in the index, or -1 when the index cannot count them.</summary>
    /// <returns>The document count, or -1.</returns>
    long GetDocumentCount();

    /// <summary>The distinct field names in the index; empty when the index cannot list them.</summary>
    /// <returns>The field names.</returns>
    IEnumerable<string> GetFieldNames();

    /// <summary>Provider properties shown on the index's details panel.</summary>
    IReadOnlyDictionary<string, object?> Metadata { get; }
}

/// <summary>Reads diagnostics through Examine's own <see cref="IIndexStats"/> and <see cref="LuceneIndex"/>.</summary>
internal sealed class ExamineIndexDiagnosticsFactory : IIndexDiagnosticsFactory
{
    /// <inheritdoc />
    public IIndexDiagnostics Create(IIndex index) => new ExamineIndexDiagnostics(index);

    /// <summary>
    /// The diagnostics of one index. The metadata keys match the ones Umbraco's Lucene diagnostics reported
    /// on 17 and 18 (<c>DefaultAnalyzer</c>, <c>LuceneDirectory</c>); Examine 4 obsoletes <c>CommitCount</c>,
    /// so 19 leaves it out.
    /// </summary>
    /// <param name="index">The physical index.</param>
    private sealed class ExamineIndexDiagnostics(IIndex index) : IIndexDiagnostics
    {
        /// <inheritdoc />
        public long GetDocumentCount() =>
            index is IIndexStats stats ? stats.GetDocumentCount() : -1;

        /// <inheritdoc />
        public IEnumerable<string> GetFieldNames() =>
            index is IIndexStats stats ? stats.GetFieldNames() : [];

        /// <inheritdoc />
        public IReadOnlyDictionary<string, object?> Metadata =>
            index is LuceneIndex lucene
                ? new Dictionary<string, object?>
                {
                    [nameof(LuceneIndex.DefaultAnalyzer)] = lucene.DefaultAnalyzer.GetType().Name,
                    ["LuceneDirectory"] = lucene.GetLuceneDirectory().GetType().Name,
                }
                : new Dictionary<string, object?>();
    }
}
#endif
