#if UMBRACO_19
using Umbraco.Cms.Core.DependencyInjection;

namespace Umbraco.Community.SearchManager.Infrastructure;

public sealed partial class SearchManagerComposer
{
    // Umbraco 19 removed the built-in Examine integration (ADR 0024): there are no core Examine
    // sources. The Umbraco Search sources are compiled into this package and registered by
    // UmbracoSearchManagerComposer, which runs after this composer.
    private static partial void AddCoreExamineSources(IUmbracoBuilder builder) { }
}
#endif
