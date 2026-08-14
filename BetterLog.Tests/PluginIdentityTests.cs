using Xunit;

namespace BetterLog.Tests;

public sealed class PluginIdentityTests
{
    [Fact]
    public void MetadataUsesBetterLogIdentity()
    {
        Assert.Equal("com.Glubus.BetterLog", BetterLogPlugin.PluginId);
        Assert.Equal("BetterLog", BetterLogPlugin.PluginName);
        Assert.Equal("0.1.0", BetterLogPlugin.PluginVersion);
    }
}
