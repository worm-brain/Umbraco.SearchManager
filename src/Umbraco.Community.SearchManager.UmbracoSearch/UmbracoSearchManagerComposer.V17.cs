#if UMBRACO_17 || UMBRACO_18
using Umbraco.Cms.Core.DependencyInjection;

namespace Umbraco.Community.SearchManager.UmbracoSearch;

public sealed partial class UmbracoSearchManagerComposer
{
    // Umbraco 17 and 18 register IIndexDiagnosticsFactory with their built-in Examine integration.
    private static partial void AddIndexDiagnostics(IUmbracoBuilder builder) { }
}
#endif
