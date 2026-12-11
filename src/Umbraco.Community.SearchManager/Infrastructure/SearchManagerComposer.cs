using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Community.SearchManager.Core.Explore;
using Umbraco.Community.SearchManager.Core.Indexes;
using Umbraco.Community.SearchManager.Core.Rebuilds;
using Umbraco.Community.SearchManager.Features.Diagnose.Fields;
using Umbraco.Community.SearchManager.Features.Diagnose.Nodes;
using Umbraco.Community.SearchManager.Features.Indexes;
using Umbraco.Community.SearchManager.Features.Rebuilds;
using Umbraco.Community.SearchManager.Features.Rebuilds.Events;
using Umbraco.Community.SearchManager.Features.Rebuilds.History;
using Umbraco.Community.SearchManager.Features.Settings;

namespace Umbraco.Community.SearchManager.Infrastructure;

/// <summary>
/// Registers Search Manager with Umbraco: the source registries, the rebuild queue and history, and
/// (on Umbraco 17 and 18) the core Examine sources. Runs automatically when the package is installed;
/// source packages (such as the Umbraco Search adapter) add their own <see cref="IIndexSource"/> the
/// same way.
/// </summary>
public sealed partial class SearchManagerComposer : IComposer
{
    /// <summary>Adds the package's services.</summary>
    /// <param name="builder">The Umbraco builder.</param>
    public void Compose(IUmbracoBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        // Settings: the SearchManager configuration section (ADR 0017).
        builder.Services.Configure<SearchManagerOptions>(
            builder.Config.GetSection(SearchManagerOptions.SectionName)
        );

        builder.Services.AddSingleton<IIndexSourceRegistry, IndexSourceRegistry>();
        builder.Services.AddScoped<IMemberIndexAccess, MemberIndexAccess>();

        // Explore: one source per engine behind a registry (ADR 0002).
        builder.Services.TryAddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<IExploreSourceRegistry, ExploreSourceRegistry>();

        // Diagnose: one small source per engine and tool, keyed by Explore's targets (ADR 0018, 0019, 0023).
        builder.Services.AddSingleton<FieldStatisticsCache>();
        builder.Services.AddScoped<INodeFactsReader, NodeFactsReader>();

        // The engine sources this major has: core Examine on 17 and 18, none on 19, where the Umbraco
        // Search sources are part of this package and register themselves (ADR 0024).
        AddCoreExamineSources(builder);

        // Rebuild queue: in-memory status, drained by a hosted service on this server.
        builder.Services.AddSingleton<IRebuildQueue, RebuildQueue>();
        builder.Services.AddSingleton<RebuildRunner>();
        builder.Services.AddHostedService<RebuildWorker>();

        // Live status: queue changes become server events for users the authorizer admits.
        builder.Services.AddHostedService<RebuildEventBroadcaster>();
        builder.EventSourceAuthorizers().Append<RebuildEventAuthorizer>();

        // Rebuild history: a package migration creates the table; the repository reads and prunes it.
        builder.Services.AddSingleton<IRebuildHistory, RebuildHistoryRepository>();
    }

    /// <summary>
    /// Registers the core Examine index, Explore and Diagnose sources, on the majors that have core
    /// Examine (SearchManagerComposer.V17.cs and .V19.cs).
    /// </summary>
    /// <param name="builder">The Umbraco builder.</param>
    private static partial void AddCoreExamineSources(IUmbracoBuilder builder);
}
