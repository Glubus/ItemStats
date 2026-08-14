using BetterLog.Persistence;
using BetterLog.Presentation;
using Xunit;

namespace BetterLog.Tests.Presentation;

public sealed class PersonalStatsTextRendererTests
{
    [Fact]
    public void RenderItemShowsTrackedMetricsAndTopThree()
    {
        var stats = new ItemPersonalStats(
            17, 42, 3, 4.25d,
            new[]
            {
                new SurvivorUsage("Loader", 7),
                new SurvivorUsage("Commando", 5),
                new SurvivorUsage("Huntress", 3)
            });

        string text = new PersonalStatsTextRenderer().RenderItem(stats);

        Assert.Contains("TRACKED BY BETTERLOG", text);
        Assert.Contains("Copies collected: 17", text);
        Assert.Contains("Kills while held: 42", text);
        Assert.Contains("Wins while held: 3", text);
        Assert.Contains("Average per completed run: 4.25", text);
        Assert.Contains("1. Loader — 7", text);
        Assert.Contains("3. Huntress — 3", text);
    }

    [Fact]
    public void RenderEquipmentUsesActivationWordingAndHandlesNoHistory()
    {
        var stats = new EquipmentPersonalStats(0, 0, new SurvivorUsage[0]);

        string text = new PersonalStatsTextRenderer().RenderEquipment(stats);

        Assert.Contains("Activations: 0", text);
        Assert.Contains("No survivor usage recorded yet.", text);
    }
}
