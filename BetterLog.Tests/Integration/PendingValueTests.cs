using BetterLog.Integration;
using Xunit;

namespace BetterLog.Tests.Integration;

public sealed class PendingValueTests
{
    [Fact]
    public void Consume_ReturnsQueuedValueOnlyOnce()
    {
        var pending = new PendingValue<string>();

        pending.Set("g13");

        Assert.Equal("g13", pending.Consume());
        Assert.Null(pending.Consume());
    }
}
