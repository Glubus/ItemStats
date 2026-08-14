using System;

namespace ItemStats.Integration
{
    internal interface IHookGroup : IDisposable
    {
        void Install();
    }
}
