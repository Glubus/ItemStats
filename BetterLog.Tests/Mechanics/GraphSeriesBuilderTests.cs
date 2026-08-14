using System;
using System.Linq;
using BetterLog.Mechanics;
using BetterLog.Presentation;
using Xunit;

namespace BetterLog.Tests.Mechanics;

public sealed class GraphSeriesBuilderTests
{
    [Fact]
    public void BuildEvaluatesGraphableFormulaForEveryStack()
    {
        var definition = new MechanicDefinition("FlatHealth", new[]
        {
            new MechanicLine("Maximum health", MechanicUnit.Health, stacks => 25d * stacks, true)
        });

        GraphSeries series = Assert.Single(new GraphSeriesBuilder().Build(definition, 8));

        Assert.Equal("Maximum health", series.Label);
        Assert.Equal(
            new[] { 25d, 50d, 75d, 100d, 125d, 150d, 175d, 200d },
            series.Points.Select(point => point.Value));
        Assert.Equal(Enumerable.Range(1, 8), series.Points.Select(point => point.StackCount));
    }

    [Fact]
    public void BuildAppliesMaximumToEveryPoint()
    {
        var definition = new MechanicDefinition("Capped", new[]
        {
            new MechanicLine("Chance", MechanicUnit.Percentage, stacks => 0.3d * stacks, true, 1d)
        });

        GraphSeries series = Assert.Single(new GraphSeriesBuilder().Build(definition, 8));

        double[] values = series.Points.Select(point => point.Value).ToArray();
        Assert.Equal(0.3d, values[0], 10);
        Assert.Equal(0.6d, values[1], 10);
        Assert.Equal(0.9d, values[2], 10);
        Assert.Equal(new[] { 1d, 1d, 1d, 1d, 1d }, values.Skip(3));
    }

    [Fact]
    public void BuildOmitsConstantAndNonGraphableLines()
    {
        var definition = new MechanicDefinition("Constants", new[]
        {
            new MechanicLine("Radius", MechanicUnit.Meters, _ => 10d, true),
            new MechanicLine("Proc", MechanicUnit.ProcCoefficient, stacks => stacks, false)
        });

        Assert.Empty(new GraphSeriesBuilder().Build(definition, 8));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(21)]
    public void BuildRejectsUnsafeStackRanges(int maximumStacks)
    {
        var definition = new MechanicDefinition("Item", new[]
        {
            new MechanicLine("Value", MechanicUnit.Number, stacks => stacks, true)
        });

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GraphSeriesBuilder().Build(definition, maximumStacks));
    }
}
