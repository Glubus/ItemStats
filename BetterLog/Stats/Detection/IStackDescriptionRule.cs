namespace BetterLog.Stats
{
    internal interface IStackDescriptionRule
    {
        string Calculate(int stackCount);
    }
}
