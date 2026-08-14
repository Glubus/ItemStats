using System;
using System.Collections.Generic;
using System.Globalization;
using RoR2;

namespace BetterLog.Tracking
{
    internal static class RoR2TrackingContext
    {
        public static bool TryGetLocalPlayer(
            out LocalUser localUser,
            out CharacterMaster master)
        {
            localUser = LocalUserManager.GetFirstLocalUser();
            master = localUser == null ? null : localUser.cachedMaster;
            return localUser != null && localUser.userProfile != null && master != null;
        }

        public static string GetProfileKey(UserProfile profile)
        {
            return profile.saveID != 0
                ? profile.saveID.ToString(CultureInfo.InvariantCulture)
                : profile.fileName;
        }

        public static string GetSurvivorName(CharacterMaster master)
        {
            if (master == null || master.bodyPrefab == null)
            {
                return "Unknown";
            }

            return master.bodyPrefab.name;
        }

        public static InventorySnapshot CaptureInventory(Inventory inventory)
        {
            Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.Ordinal);
            if (inventory == null)
            {
                return new InventorySnapshot(counts, null);
            }

            foreach (ItemDef item in ItemCatalog.allItemDefs)
            {
                if (item == null)
                {
                    continue;
                }

                int count = inventory.GetItemCountPermanent(item.itemIndex);
                if (count > 0)
                {
                    counts[item.name] = count;
                }
            }

            EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(
                inventory.currentEquipmentIndex);
            return new InventorySnapshot(counts, equipment == null ? null : equipment.name);
        }
    }
}
