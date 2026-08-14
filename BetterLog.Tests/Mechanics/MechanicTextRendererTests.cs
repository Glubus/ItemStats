using BetterLog.Mechanics;
using BetterLog.Presentation;
using Xunit;

namespace BetterLog.Tests.Mechanics;

public sealed class MechanicTextRendererTests
{
    [Fact]
    public void RenderFormatsEverySupportedUnitWithInvariantValues()
    {
        var definition = new MechanicDefinition("Formatting", new[]
        {
            new MechanicLine("Count", MechanicUnit.Number, _ => 2.5d),
            new MechanicLine("Chance", MechanicUnit.Percentage, _ => 0.1575d),
            new MechanicLine("Duration", MechanicUnit.Seconds, _ => 3d),
            new MechanicLine("Radius", MechanicUnit.Meters, _ => 8.25d),
            new MechanicLine("Healing", MechanicUnit.Health, _ => 25d),
            new MechanicLine("Damage", MechanicUnit.Multiplier, _ => 4d),
            new MechanicLine("Proc", MechanicUnit.ProcCoefficient, _ => 0.7d)
        });

        string text = new MechanicTextRenderer().Render(definition, 1);

        Assert.Equal(
            "Count: 2.5\nChance: 15.75%\nDuration: 3s\nRadius: 8.25m\n" +
            "Healing: 25 HP\nDamage: 4x\nProc: 0.7 proc",
            text);
    }

    [Fact]
    public void RenderIncludesMechanicNoteOnFollowingLine()
    {
        var definition = new MechanicDefinition("Noted", new[]
        {
            new MechanicLine("Block", MechanicUnit.Percentage, _ => 0.15d,
                note: "Uses hyperbolic stacking.")
        });

        Assert.Equal(
            "Block: 15%\n  Uses hyperbolic stacking.",
            new MechanicTextRenderer().Render(definition, 1));
    }
}
