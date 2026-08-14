using System;

namespace BetterLog.Persistence
{
    internal interface IBetterLogRepository : IDisposable
    {
        void ApplyCheckpoint(RunCheckpoint checkpoint);
        ItemPersonalStats GetItemStats(string profileKey, string itemName);
        EquipmentPersonalStats GetEquipmentStats(string profileKey, string equipmentName);
    }
}
