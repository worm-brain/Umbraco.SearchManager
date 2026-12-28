#if UMBRACO_19
using Examine;
using NSubstitute;
using Umbraco.Community.SearchManager.UmbracoSearch.Indexes;

namespace Umbraco.Community.SearchManager.UmbracoSearch.Tests.Indexes;

public sealed class ExamineIndexDiagnosticsFactoryTests
{
    [Fact]
    public void Create_IndexWithStats_ReadsCountAndFieldNames()
    {
        // Arrange
        IIndex index = Substitute.For<IIndex, IIndexStats>();
        ((IIndexStats)index).GetDocumentCount().Returns(42);
        ((IIndexStats)index).GetFieldNames().Returns(["nodeName", "Umb_Id"]);

        // Act
        IIndexDiagnostics diagnostics = new ExamineIndexDiagnosticsFactory().Create(index);

        // Assert
        Assert.Equal(
            "42: nodeName, Umb_Id",
            $"{diagnostics.GetDocumentCount()}: {string.Join(", ", diagnostics.GetFieldNames())}"
        );
    }

    [Fact]
    public void Create_IndexWithoutStats_ReportsUnknownCountNoFieldsAndNoMetadata()
    {
        // Arrange
        IIndex index = Substitute.For<IIndex>();

        // Act
        IIndexDiagnostics diagnostics = new ExamineIndexDiagnosticsFactory().Create(index);

        // Assert
        Assert.Equal(
            (-1L, 0, 0),
            (
                diagnostics.GetDocumentCount(),
                diagnostics.GetFieldNames().Count(),
                diagnostics.Metadata.Count
            )
        );
    }
}
#endif
