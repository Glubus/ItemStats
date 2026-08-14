using System;
using BepInEx.Logging;
using RoR2;

namespace BetterLog.Stats
{
    internal sealed class StatTextService
    {
        private readonly StatRegistry registry;
        private readonly AutomaticStatIndex automaticStatIndex;
        private readonly ManualLogSource logger;

        public StatTextService(
            StatRegistry registry,
            AutomaticStatIndex automaticStatIndex,
            ManualLogSource logger)
        {
            this.registry = registry ?? throw new ArgumentNullException(nameof(registry));
            this.automaticStatIndex = automaticStatIndex ??
                                      throw new ArgumentNullException(nameof(automaticStatIndex));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public bool ShouldOverride(ItemDef item)
        {
            return item != null && !registry.IsIgnored(item.itemIndex);
        }

        public bool ShouldOverride(EquipmentDef equipment)
        {
            return equipment != null && !registry.IsIgnored(equipment.equipmentIndex);
        }

        public string ForItem(ItemDef item, int stackCount, CharacterMaster master = null)
        {
            if (item == null)
            {
                return string.Empty;
            }

            string description = ResolveDescription(item.descriptionToken, item.pickupToken);
            Func<ItemStatContext, string> provider;
            if (registry.TryGet(item.itemIndex, out provider))
            {
                string stats = InvokeProvider(
                    () => provider(new ItemStatContext(item, stackCount, master)),
                    item.name);
                return AppendStats(description, stats);
            }

            string calculatedDescription;
            return automaticStatIndex.TryCalculate(item, stackCount, out calculatedDescription)
                ? calculatedDescription
                : description;
        }

        public string ForEquipment(EquipmentDef equipment, CharacterMaster master = null)
        {
            if (equipment == null)
            {
                return string.Empty;
            }

            string description = ResolveDescription(equipment.descriptionToken, equipment.pickupToken);
            Func<EquipmentStatContext, string> provider;
            if (!registry.TryGet(equipment.equipmentIndex, out provider))
            {
                return description;
            }

            string stats = InvokeProvider(
                () => provider(new EquipmentStatContext(equipment, master)),
                equipment.name);
            return AppendStats(description, stats);
        }

        private string InvokeProvider(Func<string> provider, string definitionName)
        {
            try
            {
                return provider();
            }
            catch (Exception exception)
            {
                logger.LogError("Stat provider failed for " + definitionName + ": " + exception);
                return string.Empty;
            }
        }

        private static string ResolveDescription(string descriptionToken, string fallbackToken)
        {
            string token = Language.IsTokenInvalid(descriptionToken) ? fallbackToken : descriptionToken;
            return Language.GetString(token);
        }

        private static string AppendStats(string description, string stats)
        {
            if (string.IsNullOrWhiteSpace(stats))
            {
                return description;
            }

            return description + "\n\n" + stats.Trim();
        }
    }
}
