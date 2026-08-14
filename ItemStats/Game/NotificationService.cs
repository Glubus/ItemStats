using BepInEx.Logging;
using RoR2;

namespace ItemStats.Game
{
    internal sealed class NotificationService
    {
        private readonly ManualLogSource logger;

        public NotificationService(ManualLogSource logger)
        {
            this.logger = logger;
        }

        public void PushItem(CharacterMaster master, ItemIndex itemIndex, float duration)
        {
            if (!HasAuthority(master))
            {
                return;
            }

            ItemDef item = ItemCatalog.GetItemDef(itemIndex);
            if (item == null || item.hidden)
            {
                return;
            }

            CharacterMasterNotificationQueue queue = GetQueue(master);
            if (queue == null)
            {
                return;
            }

            queue.PushNotification(
                new CharacterMasterNotificationQueue.NotificationInfo(item, null),
                duration);
        }

        public void PushEquipment(CharacterMaster master, EquipmentIndex equipmentIndex, float duration)
        {
            if (!HasAuthority(master) || equipmentIndex == EquipmentIndex.None)
            {
                return;
            }

            EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(equipmentIndex);
            if (equipment == null)
            {
                return;
            }

            CharacterMasterNotificationQueue queue = GetQueue(master);
            if (queue == null)
            {
                return;
            }

            queue.PushNotification(
                new CharacterMasterNotificationQueue.NotificationInfo(equipment, null),
                duration);
        }

        private bool HasAuthority(CharacterMaster master)
        {
            if (master != null && master.hasAuthority)
            {
                return true;
            }

            logger.LogWarning("Skipped a pickup notification without a local authoritative master.");
            return false;
        }

        private static CharacterMasterNotificationQueue GetQueue(CharacterMaster master)
        {
            return CharacterMasterNotificationQueue.GetNotificationQueueForMaster(master);
        }
    }
}
