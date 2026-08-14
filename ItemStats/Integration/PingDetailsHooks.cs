using System;
using BepInEx.Logging;
using ItemStats.Configuration;
using ItemStats.Game;
using RoR2;
using static RoR2.Chat;

namespace ItemStats.Integration
{
    internal sealed class PingDetailsHooks : IHookGroup
    {
        private readonly PluginSettings settings;
        private readonly NotificationService notificationService;
        private bool installed;

        public PingDetailsHooks(PluginSettings settings, ManualLogSource logger)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            notificationService = new NotificationService(logger);
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

            On.RoR2.PingerController.SetCurrentPing += OnSetCurrentPing;
            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            On.RoR2.PingerController.SetCurrentPing -= OnSetCurrentPing;
            installed = false;
        }

        private void OnSetCurrentPing(
            On.RoR2.PingerController.orig_SetCurrentPing original,
            PingerController controller,
            PingerController.PingInfo pingInfo)
        {
            original(controller, pingInfo);
            if (!controller.hasAuthority)
            {
                return;
            }

            PickupDef pickup = PickupResolver.Resolve(pingInfo.targetGameObject);
            if (pickup == null)
            {
                return;
            }

            CharacterMaster master = controller.GetComponent<CharacterMaster>();
            ItemDef item = ItemCatalog.GetItemDef(pickup.itemIndex);
            if (item != null)
            {
                ShowItem(master, item);
                return;
            }

            EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(pickup.equipmentIndex);
            if (equipment != null)
            {
                ShowEquipment(master, equipment);
            }
        }

        private void ShowItem(CharacterMaster master, ItemDef item)
        {
            if (settings.PingChat)
            {
                AddChatMessage(SelectPingToken(item.descriptionToken, item.pickupToken));
            }

            if (settings.PingNotification)
            {
                notificationService.PushItem(master, item.itemIndex, settings.PingNotificationDuration);
            }
        }

        private void ShowEquipment(CharacterMaster master, EquipmentDef equipment)
        {
            if (settings.PingChat)
            {
                AddChatMessage(SelectPingToken(equipment.descriptionToken, equipment.pickupToken));
            }

            if (settings.PingNotification)
            {
                notificationService.PushEquipment(
                    master,
                    equipment.equipmentIndex,
                    settings.PingNotificationDuration);
            }
        }

        private string SelectPingToken(string descriptionToken, string pickupToken)
        {
            return settings.PingChatVerbose
                ? DescriptionTokenSelector.Select(descriptionToken, pickupToken)
                : pickupToken;
        }

        private static void AddChatMessage(string token)
        {
            Chat.AddMessage(new SimpleChatMessage { baseToken = token });
        }
    }
}
