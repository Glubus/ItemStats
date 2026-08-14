namespace BetterLog.Stats
{
    internal interface IStackDescriptionDetector
    {
        IStackDescriptionRule Detect(string description);
    }
}
