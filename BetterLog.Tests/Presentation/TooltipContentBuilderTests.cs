using BetterLog.Mechanics;
using BetterLog.Presentation;
using Xunit;

namespace BetterLog.Tests.Presentation;

public sealed class TooltipContentBuilderTests
{
    [Fact]
    public void BuildAppendsMechanicsAndScalingSummaryToVanillaBody()
    {
        var definition = new MechanicDefinition("FlatHealth", new[]
        {
            new MechanicLine("Maximum health", MechanicUnit.Health, stacks => 25d * stacks, true),
            new MechanicLine("Proc coefficient", MechanicUnit.ProcCoefficient, _ => 1d)
        });

        TooltipBuildResult result = CreateBuilder().Build("Vanilla description", definition, 8);

        Assert.Contains("Vanilla description", result.BodyText);
        Assert.Contains("DESCRIPTION", result.BodyText);
        Assert.DoesNotContain("HIDDEN MECHANICS", result.BodyText);
        Assert.Contains("Maximum health: 25 HP", result.BodyText);
        Assert.Contains("Proc coefficient: 1 proc", result.BodyText);
        Assert.Contains("Maximum health: 25 HP → 200 HP", result.BodyText);
        Assert.True(result.HasGraph);
        Assert.Single(result.GraphSeries);
    }

    [Fact]
    public void BuildDoesNotInventGraphForConstantEquipment()
    {
        var definition = new MechanicDefinition("CommandMissile", new[]
        {
            new MechanicLine("Cooldown", MechanicUnit.Seconds, _ => 45d)
        });

        TooltipBuildResult result = CreateBuilder().Build("Missiles.", definition, 8);

        Assert.Contains("Cooldown: 45s", result.BodyText);
        Assert.False(result.HasGraph);
        Assert.Empty(result.GraphSeries);
        Assert.DoesNotContain("SCALING", result.BodyText);
    }

    private static TooltipContentBuilder CreateBuilder()
    {
        return new TooltipContentBuilder(
            new MechanicTextRenderer(),
            new GraphSeriesBuilder());
    }
}
