using RoR2;
using UnityEngine;

namespace ItemStats.Game
{
    internal static class PickupResolver
    {
        public static PickupDef Resolve(GameObject target)
        {
            if (target == null)
            {
                return null;
            }

            GenericPickupController pickupController = target.GetComponent<GenericPickupController>();
            if (pickupController != null)
            {
#pragma warning disable CS0618 // The replacement PickupState is not public in the bundled RoR2 API.
                PickupIndex pickupIndex = pickupController.pickupIndex;
#pragma warning restore CS0618
                return PickupCatalog.GetPickupDef(pickupIndex);
            }

            ShopTerminalBehavior terminal = target.GetComponent<ShopTerminalBehavior>();
            if (!CanReveal(terminal))
            {
                return null;
            }

            UniquePickup pickup = terminal.CurrentPickup();
            if (pickup == null || pickup.pickupIndex == PickupIndex.none)
            {
                return null;
            }

            return PickupCatalog.GetPickupDef(pickup.pickupIndex);
        }

        private static bool CanReveal(ShopTerminalBehavior terminal)
        {
            return terminal != null &&
                   !terminal.pickupIndexIsHidden &&
                   !terminal.Networkhidden &&
                   terminal.pickupDisplay != null;
        }
    }
}
