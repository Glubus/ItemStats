namespace ItemStats.Stats
{
    internal interface IStackDescriptionDetector
    {
        IStackDescriptionRule Detect(string description);
    }
}
