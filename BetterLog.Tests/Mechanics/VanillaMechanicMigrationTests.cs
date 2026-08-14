using BetterLog.Stats;
using Xunit;

namespace BetterLog.Tests.Mechanics;

public sealed class VanillaMechanicMigrationTests
{
    [Fact]
    public void StackFormulaMigratesToGraphableMechanic()
    {
        VanillaStatLine legacy = VanillaStatRegistrar.Percent(
            "Attack speed: ",
            stacks => 0.15d * stacks);

        var mechanic = legacy.ToMechanicLine();

        Assert.Equal("Attack speed", mechanic.Label);
        Assert.True(mechanic.Graphable);
        Assert.Equal(0.45d, mechanic.Evaluate(3), 10);
    }

    [Fact]
    public void ContextFormulaDoesNotClaimToHaveStackScaling()
    {
        VanillaStatLine legacy = VanillaStatRegistrar.ContextNumber(
            "Gold gained: ",
            context => context.StackCount * 3d);

        Assert.Null(legacy.ToMechanicLine());
    }
}
