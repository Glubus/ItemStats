using System;
using System.IO;
using BepInEx.Configuration;
using BetterLog.Configuration;
using Xunit;

namespace BetterLog.Tests.Configuration;

public sealed class PluginSettingsTests : IDisposable
{
    private readonly string directory = Path.Combine(
        Path.GetTempPath(), "BetterLogSettings", Guid.NewGuid().ToString("N"));

    [Fact]
    public void LoadUsesBetterLogDefaults()
    {
        Directory.CreateDirectory(directory);
        var config = new ConfigFile(Path.Combine(directory, "betterlog.cfg"), true);

        PluginSettings settings = PluginSettings.Load(config);

        Assert.True(settings.MechanicDetails);
        Assert.True(settings.ScalingGraphs);
        Assert.True(settings.PersonalTracking);
        Assert.Equal(8, settings.GraphMaximumStacks);
        Assert.False(settings.DiagnosticLogging);
    }

    [Theory]
    [InlineData(-4, 2)]
    [InlineData(1, 2)]
    [InlineData(8, 8)]
    [InlineData(99, 20)]
    public void ClampGraphMaximumUsesSafeRange(int requested, int expected)
    {
        Assert.Equal(expected, PluginSettings.ClampGraphMaximum(requested));
    }

    public void Dispose()
    {
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
