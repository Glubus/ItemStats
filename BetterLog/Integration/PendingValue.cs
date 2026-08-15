namespace BetterLog.Integration
{
    internal sealed class PendingValue<T>
        where T : class
    {
        private T value;

        public void Set(T nextValue)
        {
            value = nextValue;
        }

        public T Consume()
        {
            T current = value;
            value = null;
            return current;
        }
    }
}
