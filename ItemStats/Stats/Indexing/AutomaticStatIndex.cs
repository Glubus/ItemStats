using System;
using System.Collections.Generic;
using BepInEx.Logging;
using RoR2;

namespace ItemStats.Stats
{
    internal sealed class AutomaticStatIndex
    {
        private readonly Dictionary<ItemIndex, IStackDescriptionRule> rules =
            new Dictionary<ItemIndex, IStackDescriptionRule>();

        private readonly IStackDescriptionDetector detector;
        private readonly ManualLogSource logger;

        public AutomaticStatIndex(IStackDescriptionDetector detector, ManualLogSource logger)
        {
            this.detector = detector ?? throw new ArgumentNullException(nameof(detector));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Build()
        {
            rules.Clear();
            foreach (ItemDef item in ItemCatalog.allItemDefs)
            {
                Index(item);
            }

            logger.LogInfo("Indexed automatic stack rules for " + rules.Count + " items.");
        }

        public bool TryCalculate(ItemDef item, int stackCount, out string description)
        {
            IStackDescriptionRule rule;
            if (!rules.TryGetValue(item.itemIndex, out rule))
            {
                description = null;
                return false;
            }

            description = rule.Calculate(stackCount);
            return true;
        }

        private void Index(ItemDef item)
        {
            if (item == null)
            {
                return;
            }

            string description = ResolveDescription(item);
            IStackDescriptionRule rule = detector.Detect(description);
            if (rule != null)
            {
                rules[item.itemIndex] = rule;
            }
        }

        private static string ResolveDescription(ItemDef item)
        {
            string token = Language.IsTokenInvalid(item.descriptionToken)
                ? item.pickupToken
                : item.descriptionToken;
            return Language.GetString(token);
        }
    }
}
