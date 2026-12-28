using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Infrastructure.Manifest;
using Umbraco.Community.SearchManager.Core.Diagnose;
using Umbraco.Community.SearchManager.Core.Explore;
using Umbraco.Community.SearchManager.Core.Indexes;
using Umbraco.Community.SearchManager.Infrastructure;
using Umbraco.Community.SearchManager.UmbracoSearch.Backoffice;
using Umbraco.Community.SearchManager.UmbracoSearch.Diagnose;
using Umbraco.Community.SearchManager.UmbracoSearch.Explore;
using Umbraco.Community.SearchManager.UmbracoSearch.Indexes;
using Umbraco.Extensions;

namespace Umbraco.Community.SearchManager.UmbracoSearch;

/// <summary>
/// Adds Umbraco Search to Search Manager: registers the Umbraco Search index and Explore sources. Runs
/// automatically when the adapter package is installed, after the main package's composer so the
/// core Examine indexes are listed first.
/// </summary>
[ComposeAfter(typeof(SearchManagerComposer))]
public sealed partial class UmbracoSearchManagerComposer : IComposer
{
    /// <summary>Adds the adapter's services.</summary>
    /// <param name="builder">The Umbraco builder.</param>
    public void Compose(IUmbracoBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Reads the physical indexes: Umbraco's diagnostics on 17 and 18, the adapter's own on 19.
        AddIndexDiagnostics(builder);

        builder.Services.AddSingleton<IIndexSource, UmbracoSearchIndexSource>();

        // Explore: chips compiled to ISearcher.SearchAsync (ADR 0016).
        // Registered as itself too, so Diagnose compiles chips exactly as Explore does.
        builder.Services.AddSingleton<UmbracoSearchExploreSource>();
        builder.Services.AddSingleton<IExploreSource>(services =>
            services.GetRequiredService<UmbracoSearchExploreSource>()
        );

        // Diagnose: field statistics, "Find a node" and the analyzer (ADR 0018, 0019, 0023).
        builder.Services.AddSingleton<IFieldStatisticsSource, UmbracoSearchFieldStatisticsSource>();
        builder.Services.AddSingleton<INodePresenceSource, UmbracoSearchNodePresenceSource>();
        builder.Services.AddSingleton<IAnalyzerSource, UmbracoSearchAnalyzerSource>();

        // The Search Manager box on Umbraco Search's index page.
        builder.Services.AddSingleton<IPackageManifestReader, SearchIndexBoxManifestReader>();

        // Rebuilds: Umbraco Search only announces its rebuilds through notifications.
        builder.Services.AddSingleton<UmbracoSearchRebuildTracker>();
        builder.Services.AddSingleton<UmbracoSearchExternalRebuildRecorder>();
        builder.AddNotificationHandler<
            IndexRebuildStartingNotification,
            UmbracoSearchRebuildNotificationHandler
        >();
        builder.AddNotificationHandler<
            IndexRebuildCompletedNotification,
            UmbracoSearchRebuildNotificationHandler
        >();
    }

    /// <summary>
    /// Registers what reads a physical index's diagnostics, where Umbraco does not
    /// (UmbracoSearchManagerComposer.V17.cs and .V19.cs).
    /// </summary>
    /// <param name="builder">The Umbraco builder.</param>
    private static partial void AddIndexDiagnostics(IUmbracoBuilder builder);
}
