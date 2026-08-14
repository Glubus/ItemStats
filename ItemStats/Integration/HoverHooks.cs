using System;
using ItemStats.Stats;
using RoR2;
using RoR2.UI;

namespace ItemStats.Integration
{
    internal sealed class HoverHooks : IHookGroup
    {
        private readonly StatTextService statTextService;
        private bool installed;

        public HoverHooks(StatTextService statTextService)
        {
            this.statTextService = statTextService ??
                                   throw new ArgumentNullException(nameof(statTextService));
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

            On.RoR2.UI.ItemIcon.SetItemIndex_ItemIndex_int_float += OnSetItemIndex;
            On.RoR2.UI.EquipmentIcon.Update += OnEquipmentIconUpdate;
            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            On.RoR2.UI.ItemIcon.SetItemIndex_ItemIndex_int_float -= OnSetItemIndex;
            On.RoR2.UI.EquipmentIcon.Update -= OnEquipmentIconUpdate;
            installed = false;
        }

        private void OnSetItemIndex(
            On.RoR2.UI.ItemIcon.orig_SetItemIndex_ItemIndex_int_float original,
            ItemIcon icon,
            ItemIndex itemIndex,
            int itemCount,
            float duration)
        {
            original(icon, itemIndex, itemCount, duration);

            ItemDef item = ItemCatalog.GetItemDef(itemIndex);
            if (!statTextService.ShouldOverride(item) || icon.tooltipProvider == null)
            {
                return;
            }

            icon.tooltipProvider.overrideBodyText = statTextService.ForItem(item, itemCount);
        }

        private void OnEquipmentIconUpdate(
            On.RoR2.UI.EquipmentIcon.orig_Update original,
            EquipmentIcon icon)
        {
            original(icon);
            if (!CanUpdateEquipmentTooltip(icon))
            {
                return;
            }

            EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(
                icon.targetEquipmentSlot.equipmentIndex);
            if (!statTextService.ShouldOverride(equipment))
            {
                return;
            }

            icon.tooltipProvider.overrideBodyText = statTextService.ForEquipment(equipment);
        }

        private static bool CanUpdateEquipmentTooltip(EquipmentIcon icon)
        {
            return icon.hasEquipment &&
                   icon.tooltipProvider != null &&
                   icon.targetEquipmentSlot != null;
        }
    }
}
