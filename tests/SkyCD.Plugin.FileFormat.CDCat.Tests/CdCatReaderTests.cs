using System.Linq;
using System.Threading.Tasks;
using SkyCD.Plugin.FileFormat.CDCat.Exceptions;
using SkyCD.Plugin.FileFormat.CDCat.Models;
using SkyCD.SDK.Capabilities.Catalog;
using SkyCD.SDK.Capabilities.FileFormats;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDCat.Tests;

public sealed class CdCatReaderTests
{
    private readonly IFileReader reader = new CdCatHcfPlugin();

    [Fact]
    public async Task ReadsGzipCatalogAsTypedRecords()
    {
        using var workspace = new TestWorkspace();
        var result = reader.ReadAsync(CdCatTestHelper.EnsureSampleHcfExists(workspace));
        var records = await result.Records.ToArrayAsync();
        var medium = Assert.Single(records, record => record.Name == "Audio CD");
        var folder = Assert.Single(records, record => record.Name == "Music");
        var file = Assert.Single(records, record => record.Name == "track01.mp3");

        Assert.Equal(CatalogRecordKind.Media, medium.Kind);
        Assert.Equal(medium.Id, folder.ParentId);
        Assert.Equal(folder.Id, file.ParentId);
        Assert.Equal(4_718_592, file.Size);
        Assert.Equal(2, Assert.IsType<CdCatHcfImportSummary>(result.Metadata["importSummary"]).MediaCount);
    }

    [Fact]
    public async Task PreservesTypedUnsupportedVersionError()
    {
        using var workspace = new TestWorkspace();
        var path = workspace.CreateFile("unsupported.hcf", CdCatTestHelper.CreateGzipXml(CdCatTestHelper.Version30Xml));
        await Assert.ThrowsAsync<CdCatUnsupportedVersionException>(async () =>
            await reader.ReadAsync(path).Records.ToArrayAsync());
    }
}
