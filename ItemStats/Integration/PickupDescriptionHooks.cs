using System;
using ItemStats.Stats;
using RoR2;
using RoR2.UI;

namespace ItemStats.Integration
{
    internal sealed class PickupDescriptionHooks : IHookGroup
    {
        private readonly StatTextService statTextService;
        private bool installed;

        public PickupDescriptionHooks(StatTextService statTextService)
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

            On.RoR2.UI.GenericNotification.SetItem += OnSetItem;
            On.RoR2.UI.GenericNotification.SetEquipment += OnSetEquipment;
            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            On.RoR2.UI.GenericNotification.SetItem -= OnSetItem;
            On.RoR2.UI.GenericNotification.SetEquipment -= OnSetEquipment;
            installed = false;
        }

        private void OnSetItem(
            On.RoR2.UI.GenericNotification.orig_SetItem original,
            GenericNotification notification,
            ItemDef item)
        {
            original(notification, item);
            if (!statTextService.ShouldOverride(item))
            {
                return;
            }

            notification.descriptionText.token = DescriptionTokenSelector.Select(
                item.descriptionToken,
                item.pickupToken);
        }

        private void OnSetEquipment(
            On.RoR2.UI.GenericNotification.orig_SetEquipment original,
            GenericNotification notification,
            EquipmentDef equipment)
        {
            original(notification, equipment);
            if (!statTextService.ShouldOverride(equipment))
            {
                return;
            }

            notification.descriptionText.token = DescriptionTokenSelector.Select(
                equipment.descriptionToken,
                equipment.pickupToken);
        }
    }
}
