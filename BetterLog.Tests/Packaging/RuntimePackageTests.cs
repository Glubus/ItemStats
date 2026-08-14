using Xunit;

namespace BetterLog.Tests.Packaging;

public sealed class RuntimePackageTests
{
    [Fact]
    public void StagedPlugin_IncludesHookAssemblyRequiredAtRuntime()
    {
        var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
        var packageDirectory = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "BetterLog", "bin", configuration, "netstandard2.1", "plugin", "BetterLog"));

        Assert.True(
            File.Exists(Path.Combine(packageDirectory, "MMHOOK_RoR2.dll")),
            "The staged plugin must include MMHOOK_RoR2.dll because the dev profile does not generate it.");
    }
}
