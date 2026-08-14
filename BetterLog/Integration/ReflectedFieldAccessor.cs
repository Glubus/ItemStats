using System;
using System.Reflection;

namespace BetterLog.Integration
{
    internal sealed class ReflectedFieldAccessor<TTarget, TValue>
    {
        private readonly FieldInfo field;

        public ReflectedFieldAccessor(string fieldName)
        {
            field = typeof(TTarget).GetField(
                fieldName,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                ?? throw new MissingFieldException(typeof(TTarget).FullName, fieldName);
        }

        public TValue Get(TTarget target)
        {
            return (TValue)field.GetValue(target);
        }

        public void Set(TTarget target, TValue value)
        {
            field.SetValue(target, value);
        }
    }
}
