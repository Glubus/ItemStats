using BetterLog.Mechanics;
using RoR2;
using Xunit;

namespace BetterLog.Tests.Mechanics;

public sealed class MechanicCatalogTests
{
    [Fact]
    public void RegisterAndResolveItemDefinition()
    {
        var catalog = new MechanicCatalog();
        var definition = new MechanicDefinition("Syringe", new[]
        {
            new MechanicLine("Attack speed", MechanicUnit.Percentage, stacks => 0.15d * stacks)
        });

        catalog.Register((ItemIndex)12, definition);

        Assert.True(catalog.TryGet((ItemIndex)12, out MechanicDefinition resolved));
        Assert.Same(definition, resolved);
    }

    [Fact]
    public void RegisterAndResolveEquipmentDefinitionIndependently()
    {
        var catalog = new MechanicCatalog();
        var definition = new MechanicDefinition("CommandMissile", new[]
        {
            new MechanicLine("Cooldown", MechanicUnit.Seconds, _ => 45d)
        });

        catalog.Register((EquipmentIndex)4, definition);

        Assert.True(catalog.TryGet((EquipmentIndex)4, out MechanicDefinition resolved));
        Assert.Same(definition, resolved);
        Assert.False(catalog.TryGet((ItemIndex)4, out _));
    }
}
