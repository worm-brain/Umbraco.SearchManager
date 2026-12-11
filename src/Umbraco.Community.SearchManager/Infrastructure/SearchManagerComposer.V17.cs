#if UMBRACO_17 || UMBRACO_18
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Community.SearchManager.Core.Diagnose;
using Umbraco.Community.SearchManager.Core.Explore;
using Umbraco.Community.SearchManager.Core.Indexes;
using Umbraco.Community.SearchManager.Features.Diagnose.Analysis;
using Umbraco.Community.SearchManager.Features.Diagnose.Fields;
using Umbraco.Community.SearchManager.Features.Diagnose.Nodes;
using Umbraco.Community.SearchManager.Features.Explore;
using Umbraco.Community.SearchManager.Features.Indexes;

namespace Umbraco.Community.SearchManager.Infrastructure;

public sealed partial class SearchManagerComposer
{
    // Umbraco 17 and 18 ship the built-in Examine integration, so the package lists, explores and
    // diagnoses its indexes. Registered before any source package's composer runs, so core Examine
    // indexes are listed first.
    private static partial void AddCoreExamineSources(IUmbracoBuilder builder)
    {
        builder.Services.AddSingleton<IIndexSource, ExamineIndexSource>();
        builder.Services.AddSingleton<IExploreSource, ExamineExploreSource>();
        builder.Services.AddSingleton<IFieldStatisticsSource, ExamineFieldStatisticsSource>();
        builder.Services.AddSingleton<INodePresenceSource, ExamineNodePresenceSource>();
        builder.Services.AddSingleton<IAnalyzerSource, ExamineAnalyzerSource>();
    }
}
#endif
