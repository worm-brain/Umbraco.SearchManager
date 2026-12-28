#if UMBRACO_19
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Community.SearchManager.UmbracoSearch.Indexes;

namespace Umbraco.Community.SearchManager.UmbracoSearch;

public sealed partial class UmbracoSearchManagerComposer
{
    // Umbraco 19 removed IIndexDiagnosticsFactory with the built-in Examine integration (ADR 0024).
    private static partial void AddIndexDiagnostics(IUmbracoBuilder builder) =>
        builder.Services.AddSingleton<IIndexDiagnosticsFactory, ExamineIndexDiagnosticsFactory>();
}
#endif
