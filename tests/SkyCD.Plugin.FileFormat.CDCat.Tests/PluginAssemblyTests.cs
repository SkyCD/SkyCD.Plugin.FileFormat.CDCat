using System.Reflection;
using SkyCD.Testing;
using Xunit;

namespace SkyCD.Plugin.FileFormat.CDCat.Tests;

public sealed class PluginAssemblyTests
{
    [Fact]
    public void AssemblyExposesPluginCapabilities()
    {
        var metadata = PluginAssemblyMetadata.Inspect(Assembly.Load("SkyCD.Plugin.FileFormat.CDCat"));

        Assert.NotEmpty(metadata.CapabilityTypes);
    }
}
