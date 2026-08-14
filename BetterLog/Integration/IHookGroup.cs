using System;

namespace BetterLog.Integration
{
    internal interface IHookGroup : IDisposable
    {
        void Install();
    }
}
