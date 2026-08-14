using BetterLog.Integration;
using Xunit;

namespace BetterLog.Tests.Integration;

public sealed class ReflectedFieldAccessorTests
{
    [Fact]
    public void GetAndSet_WorkForPrivateRuntimeFields()
    {
        var target = new PrivateTarget();
        var accessor = new ReflectedFieldAccessor<PrivateTarget, string>("value");

        Assert.Equal("vanilla", accessor.Get(target));

        accessor.Set(target, "decorated");

        Assert.Equal("decorated", target.Read());
    }

    private sealed class PrivateTarget
    {
        private string value = "vanilla";

        public string Read() => value;
    }
}
