using BetterLog.Mechanics;
using Xunit;

namespace BetterLog.Tests.Mechanics;

public sealed class EquipmentMechanicRegistrarTests
{
    [Fact]
    public void CreateDefinitionExposesCooldownWithoutFakeScaling()
    {
        MechanicDefinition definition = EquipmentMechanicRegistrar.CreateDefinition(
            "CommandMissile",
            45d);

        MechanicLine cooldown = Assert.Single(definition.Lines);
        Assert.Equal("Cooldown", cooldown.Label);
        Assert.Equal(MechanicUnit.Seconds, cooldown.Unit);
        Assert.Equal(45d, cooldown.Evaluate(1));
        Assert.False(cooldown.Graphable);
    }
}
