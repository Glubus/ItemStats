using System;
using static ItemStats.Stats.VanillaStatRegistrar;

namespace ItemStats.Stats
{
    internal static class VanillaUncommonStats
    {
        public static void Register(VanillaStatRegistrar stats)
        {
            RegisterMissile(stats);
            RegisterBandolier(stats);
            RegisterWarCryOnMultiKill(stats);
            RegisterSlowOnHit(stats);
            RegisterDeathMark(stats);
            RegisterEquipmentMagazine(stats);
            RegisterBonusGoldPackOnKill(stats);
            RegisterSeed(stats);
            RegisterHealOnCrit(stats);
            RegisterFeather(stats);
            RegisterMoveSpeedOnKill(stats);
            RegisterStrengthenBurn(stats);
            RegisterInfusion(stats);
            RegisterFireRing(stats);
            RegisterTPHealingNova(stats);
            RegisterExecuteLowHealthElite(stats);
            RegisterPhasing(stats);
            RegisterAttackSpeedOnCrit(stats);
            RegisterThorns(stats);
            RegisterSprintOutOfCombat(stats);
            RegisterSprintArmor(stats);
            RegisterIceRing(stats);
            RegisterPrimarySkillShuriken(stats);
            RegisterSquid(stats);
            RegisterChainLightning(stats);
            RegisterEnergizedOnEquipmentUse(stats);
            RegisterJumpBoost(stats);
            RegisterExplodeOnDeath(stats);
            RegisterExtraStatsOnLevelUp(stats);
            RegisterLowerPricedChests(stats);
            RegisterFreeChest(stats);

            RegisterExpansionItems(stats);
        }

        private static void RegisterExpansionItems(VanillaStatRegistrar stats)
        {
            RegisterExtraShrineItem(stats);
            RegisterIncreasePrimaryDamage(stats);
            RegisterTriggerEnemyDebuffs(stats);
            RegisterKnockBackHitEnemies(stats);
            RegisterTeleportOnLowHealth(stats);
            RegisterJumpDamageStrike(stats);
            RegisterShieldBooster(stats);
            RegisterSpeedOnPickup(stats);
            RegisterDronesDropDynamite(stats);
        }

        private static void RegisterDronesDropDynamite(VanillaStatRegistrar stats)
        {
            const string catalogName = "DronesDropDynamite";

            const double dynamiteDamageParameter1 = 2.4d;
            const double dynamiteDamageParameter2 = 0.85d;
            const double dynamiteDamageParameter3 = 1d;

            stats.Add(catalogName, Percent("Dynamite damage: ", n => dynamiteDamageParameter1 + dynamiteDamageParameter2 * (n - dynamiteDamageParameter3)));
        }

        private static void RegisterSpeedOnPickup(VanillaStatRegistrar stats)
        {
            const string catalogName = "SpeedOnPickup";

            const double maximumStacksParameter1 = 2d;
            const double maximumStacksParameter2 = 1d;
            const double maximumBonusStatsParameter1 = 0.02d;
            const double maximumBonusStatsParameter2 = 0.01d;
            const double maximumBonusStatsParameter3 = 3d;

            stats.Add(catalogName,
            Number("Maximum stacks: ", n => maximumStacksParameter1 * n + maximumStacksParameter2),
            Percent("Maximum bonus stats: ", n => (maximumBonusStatsParameter1 * n + maximumBonusStatsParameter2) * maximumBonusStatsParameter3));
        }

        private static void RegisterShieldBooster(VanillaStatRegistrar stats)
        {
            const string catalogName = "ShieldBooster";

            const double armorParameter1 = 30d;

            stats.Add(catalogName, Number("Armor: ", n => armorParameter1 * n));
        }

        private static void RegisterJumpDamageStrike(VanillaStatRegistrar stats)
        {
            const string catalogName = "JumpDamageStrike";

            const double explosionDamageParameter1 = 1.2d;
            const double explosionDamageParameter2 = 2.8d;
            const double maximumRadiusParameter1 = 24.8d;
            const double maximumRadiusParameter2 = 7.5d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Explosion damage: ", n => explosionDamageParameter1 + explosionDamageParameter2 * n),
            Meters("Maximum radius: ", n => maximumRadiusParameter1 + maximumRadiusParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterTeleportOnLowHealth(VanillaStatRegistrar stats)
        {
            const string catalogName = "TeleportOnLowHealth";

            const double barrierOnActivationParameter1 = 0.6d;

            stats.Add(catalogName,
            Number("Uses per stage: ", n => n),
            Percent("Barrier on activation: ", n => barrierOnActivationParameter1));
        }

        private static void RegisterKnockBackHitEnemies(VanillaStatRegistrar stats)
        {
            const string catalogName = "KnockBackHitEnemies";

            const double maximumLaunchesParameter1 = 1d;
            const double maximumDamageBonusParameter1 = 0.2d;
            const double maximumDamageBonusParameter2 = 0.1d;

            stats.Add(catalogName,
            Number("Maximum launches: ", n => maximumLaunchesParameter1 + n),
            Percent("Maximum damage bonus: ", n => maximumDamageBonusParameter1 + maximumDamageBonusParameter2 * n));
        }

        private static void RegisterTriggerEnemyDebuffs(VanillaStatRegistrar stats)
        {
            const string catalogName = "TriggerEnemyDebuffs";

            const double rangeParameter1 = 15d;
            const double rangeParameter2 = 5d;

            stats.Add(catalogName,
            Number("Debuff transfers: ", n => n),
            Meters("Range: ", n => rangeParameter1 + rangeParameter2 * n));
        }

        private static void RegisterIncreasePrimaryDamage(VanillaStatRegistrar stats)
        {
            const string catalogName = "IncreasePrimaryDamage";

            const double maximumChargesParameter1 = 4d;
            const double primaryDamageParameter1 = 1.75d;
            const double primaryDamageParameter2 = 0.5d;
            const double primaryDamageParameter3 = 1d;

            stats.Add(catalogName,
            Number("Maximum charges: ", n => maximumChargesParameter1 + n),
            Percent("Primary damage: ", n => primaryDamageParameter1 + primaryDamageParameter2 * (n - primaryDamageParameter3)));
        }

        private static void RegisterExtraShrineItem(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExtraShrineItem";

            const double shrineRewardUpgradeChanceParameter1 = 0.3d;
            const double shrineRewardUpgradeChanceParameter2 = 0.1d;

            stats.Add(catalogName, Percent("Shrine reward upgrade chance: ", n => shrineRewardUpgradeChanceParameter1 + shrineRewardUpgradeChanceParameter2 * n));
        }

        private static void RegisterExplodeOnDeath(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExplodeOnDeath";

            const double explosionDamageParameter1 = 0.7d;
            const double explosionDamageParameter2 = 2.8d;
            const double explosionRadiusParameter1 = 9.6d;
            const double explosionRadiusParameter2 = 2.4d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Explosion damage: ", n => explosionDamageParameter1 + explosionDamageParameter2 * n),
            Meters("Explosion radius: ", n => explosionRadiusParameter1 + explosionRadiusParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterJumpBoost(VanillaStatRegistrar stats)
        {
            const string catalogName = "JumpBoost";

            const double horizontalBoostParameter1 = 10d;

            stats.Add(catalogName, Meters("Horizontal boost: ", n => horizontalBoostParameter1 * n));
        }

        private static void RegisterEnergizedOnEquipmentUse(VanillaStatRegistrar stats)
        {
            const string catalogName = "EnergizedOnEquipmentUse";

            const double buffDurationParameter1 = 4d;

            stats.Add(catalogName, Seconds("Buff duration: ", n => buffDurationParameter1 + buffDurationParameter1 * n));
        }

        private static void RegisterChainLightning(VanillaStatRegistrar stats)
        {
            const string catalogName = "ChainLightning";

            const double procChanceAtProc10Parameter1 = 0.25d;
            const double targetsParameter1 = 1d;
            const double targetsParameter2 = 2d;
            const double rangeParameter1 = 18d;
            const double rangeParameter2 = 2d;
            const double procCoefficientParameter1 = 0.2d;

            stats.Add(catalogName,
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
            Number("Targets: ", n => targetsParameter1 + targetsParameter2 * n),
            Meters("Range: ", n => rangeParameter1 + rangeParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterSquid(VanillaStatRegistrar stats)
        {
            const string catalogName = "Squid";

            const double squidPolypAttackSpeedParameter1 = 1d;

            stats.Add(catalogName, Percent("Squid Polyp attack speed: ", n => squidPolypAttackSpeedParameter1 * n));
        }

        private static void RegisterPrimarySkillShuriken(VanillaStatRegistrar stats)
        {
            const string catalogName = "PrimarySkillShuriken";

            const double maximumChargesParameter1 = 2d;
            const double shurikenDamageParameter1 = 3d;
            const double rechargeTimeParameter1 = 10d;
            const double rechargeTimeParameter2 = 2d;

            stats.Add(catalogName,
            Number("Maximum charges: ", n => maximumChargesParameter1 + n),
            Percent("Shuriken damage: ", n => shurikenDamageParameter1 + n),
            Seconds("Recharge time: ", n => rechargeTimeParameter1 / (rechargeTimeParameter2 + n)));
        }

        private static void RegisterIceRing(VanillaStatRegistrar stats)
        {
            const string catalogName = "IceRing";

            const double slowDurationParameter1 = 3d;
            const double iceBlastDamageParameter1 = 2.5d;

            stats.Add(catalogName,
            Seconds("Slow duration: ", n => slowDurationParameter1 * n),
            Percent("Ice blast damage: ", n => iceBlastDamageParameter1 * n));
        }

        private static void RegisterSprintArmor(VanillaStatRegistrar stats)
        {
            const string catalogName = "SprintArmor";

            const double armorWhileSprintingParameter1 = 30d;

            stats.Add(catalogName, Number("Armor while sprinting: ", n => armorWhileSprintingParameter1 * n));
        }

        private static void RegisterSprintOutOfCombat(VanillaStatRegistrar stats)
        {
            const string catalogName = "SprintOutOfCombat";

            const double movementSpeedParameter1 = 0.3d;

            stats.Add(catalogName, Percent("Movement speed: ", n => movementSpeedParameter1 * n));
        }

        private static void RegisterThorns(VanillaStatRegistrar stats)
        {
            const string catalogName = "Thorns";

            const double targetsParameter1 = 3d;
            const double targetsParameter2 = 2d;
            const double radiusParameter1 = 15d;
            const double radiusParameter2 = 10d;
            const double procCoefficientParameter1 = 0.5d;

            stats.Add(catalogName,
            Number("Targets: ", n => targetsParameter1 + targetsParameter2 * n),
            Meters("Radius: ", n => radiusParameter1 + radiusParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterAttackSpeedOnCrit(VanillaStatRegistrar stats)
        {
            const string catalogName = "AttackSpeedOnCrit";

            const double maximumAttackSpeedParameter1 = 0.12d;
            const double maximumAttackSpeedParameter2 = 0.24d;
            const double criticalChanceParameter1 = 0.05d;

            stats.Add(catalogName,
            Percent("Maximum attack speed: ", n => maximumAttackSpeedParameter1 + maximumAttackSpeedParameter2 * n),
            Percent("Critical chance: ", n => criticalChanceParameter1));
        }

        private static void RegisterPhasing(VanillaStatRegistrar stats)
        {
            const string catalogName = "Phasing";

            const double rechargeTimeParameter1 = 30d;
            const double rechargeTimeParameter2 = 0.5d;

            stats.Add(catalogName, Seconds("Recharge time: ", n => VanillaFormula.ExponentialCooldown(rechargeTimeParameter1, rechargeTimeParameter2, n)));
        }

        private static void RegisterExecuteLowHealthElite(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExecuteLowHealthElite";

            const double eliteExecutionThresholdParameter1 = 0.13d;

            stats.Add(catalogName,
            Percent("Elite execution threshold: ", n => VanillaFormula.Hyperbolic(eliteExecutionThresholdParameter1, eliteExecutionThresholdParameter1, n)));
        }

        private static void RegisterTPHealingNova(VanillaStatRegistrar stats)
        {
            const string catalogName = "TPHealingNova";

            stats.Add(catalogName, Number("Healing novas: ", n => n));
        }

        private static void RegisterFireRing(VanillaStatRegistrar stats)
        {
            const string catalogName = "FireRing";

            const double fireTornadoDamageParameter1 = 3d;
            const double procCoefficientParameter1 = 0d;

            stats.Add(catalogName,
            Percent("Fire tornado damage: ", n => fireTornadoDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterInfusion(VanillaStatRegistrar stats)
        {
            const string catalogName = "Infusion";

            const double healthGainCapParameter1 = 100d;

            stats.Add(catalogName,
            Health("Health gained per kill: ", n => n),
            Health("Health gain cap: ", n => healthGainCapParameter1 * n));
        }

        private static void RegisterStrengthenBurn(VanillaStatRegistrar stats)
        {
            const string catalogName = "StrengthenBurn";

            const double burnDamageBonusParameter1 = 3d;

            stats.Add(catalogName, Percent("Burn damage bonus: ", n => burnDamageBonusParameter1 * n));
        }

        private static void RegisterMoveSpeedOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "MoveSpeedOnKill";

            const double buffDurationParameter1 = 0.5d;

            stats.Add(catalogName, Seconds("Buff duration: ", n => buffDurationParameter1 + buffDurationParameter1 * n));
        }

        private static void RegisterFeather(VanillaStatRegistrar stats)
        {
            const string catalogName = "Feather";

            stats.Add(catalogName, Number("Extra jumps: ", n => n));
        }

        private static void RegisterHealOnCrit(VanillaStatRegistrar stats)
        {
            const string catalogName = "HealOnCrit";

            const double healingAtProc10Parameter1 = 4d;
            const double criticalChanceParameter1 = 0.05d;

            stats.Add(catalogName,
            Health("Healing at proc 1.0: ", n => healingAtProc10Parameter1 + healingAtProc10Parameter1 * n),
            Percent("Critical chance: ", n => criticalChanceParameter1));
        }

        private static void RegisterSeed(VanillaStatRegistrar stats)
        {
            const string catalogName = "Seed";

            stats.Add(catalogName, Health("Healing on hit at proc 1.0: ", n => n));
        }

        private static void RegisterBonusGoldPackOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "BonusGoldPackOnKill";

            const double tomeDropChanceParameter1 = 0.04d;

            stats.Add(catalogName, Percent("Tome drop chance: ", n => tomeDropChanceParameter1 * n));
        }

        private static void RegisterEquipmentMagazine(VanillaStatRegistrar stats)
        {
            const string catalogName = "EquipmentMagazine";

            const double cooldownReductionParameter1 = 0.15d;

            stats.Add(catalogName,
            Number("Extra equipment charges: ", n => n),
            Percent("Cooldown reduction: ", n => VanillaFormula.Exponential(cooldownReductionParameter1, cooldownReductionParameter1, n)));
        }

        private static void RegisterDeathMark(VanillaStatRegistrar stats)
        {
            const string catalogName = "DeathMark";

            const double markDurationParameter1 = 7d;

            stats.Add(catalogName, Seconds("Mark duration: ", n => markDurationParameter1 * n));
        }

        private static void RegisterSlowOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "SlowOnHit";

            const double slowDurationParameter1 = 2d;

            stats.Add(catalogName, Seconds("Slow duration: ", n => slowDurationParameter1 * n));
        }

        private static void RegisterWarCryOnMultiKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "WarCryOnMultiKill";

            const double frenzyDurationParameter1 = 2d;
            const double frenzyDurationParameter2 = 4d;

            stats.Add(catalogName, Seconds("Frenzy duration: ", n => frenzyDurationParameter1 + frenzyDurationParameter2 * n));
        }

        private static void RegisterBandolier(VanillaStatRegistrar stats)
        {
            const string catalogName = "Bandolier";

            stats.Add(catalogName, Percent("Drop chance: ", VanillaFormula.Bandolier));
        }

        private static void RegisterMissile(VanillaStatRegistrar stats)
        {
            const string catalogName = "Missile";

            const double missileDamageParameter1 = 3d;
            const double procChanceAtProc10Parameter1 = 0.1d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Missile damage: ", n => missileDamageParameter1 * n),
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
                Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterExtraStatsOnLevelUp(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExtraStatsOnLevelUp";
            const double baseStoredStats = 0.15d;
            const double storedStatsPerStack = 0.05d;

            stats.Add(
                catalogName,
                Percent(
                    "Stats stored per level: ",
                    stacks => baseStoredStats + storedStatsPerStack * stacks));
        }

        private static void RegisterLowerPricedChests(VanillaStatRegistrar stats)
        {
            const string catalogName = "LowerPricedChests";
            const double firstUpgradeChance = 0.3d;
            const double secondUpgradeChance = 0.15d;
            const double thirdUpgradeChance = 0.01d;
            const double hyperbolicBase = 0.05d;
            const double noUpgradeChance = 0d;
            const double maximumUpgradeChance = 1d;
            const int singleItemStackCount = 1;
            const int firstChainedRollStackCount = 3;

            stats.Add(
                catalogName,
                Percent(
                    "At least two items: ",
                    stacks => stacks == singleItemStackCount
                        ? noUpgradeChance
                        : Math.Min(
                            firstUpgradeChance +
                            VanillaFormula.Hyperbolic(hyperbolicBase, hyperbolicBase, stacks),
                            maximumUpgradeChance)),
                Percent(
                    "Third upgrade roll: ",
                    stacks => stacks < firstChainedRollStackCount
                        ? noUpgradeChance
                        : secondUpgradeChance),
                Percent(
                    "Fourth upgrade roll: ",
                    stacks => stacks < firstChainedRollStackCount
                        ? noUpgradeChance
                        : thirdUpgradeChance));
        }

        private static void RegisterFreeChest(VanillaStatRegistrar stats)
        {
            const string catalogName = "FreeChest";
            const double commonWeight = 0.79d;
            const double uncommonWeightPerStack = 0.2d;
            const double legendaryWeightPerStackSquared = 0.01d;

            stats.Add(
                catalogName,
                Percent("Common chance: ", stacks => ShippingChance(stacks, commonWeight, uncommonWeightPerStack, legendaryWeightPerStackSquared, 0)),
                Percent("Uncommon chance: ", stacks => ShippingChance(stacks, commonWeight, uncommonWeightPerStack, legendaryWeightPerStackSquared, 1)),
                Percent("Legendary chance: ", stacks => ShippingChance(stacks, commonWeight, uncommonWeightPerStack, legendaryWeightPerStackSquared, 2)));
        }

        private static double ShippingChance(
            int stacks,
            double commonWeight,
            double uncommonWeightPerStack,
            double legendaryWeightPerStackSquared,
            int selectedWeight)
        {
            double uncommonWeight = uncommonWeightPerStack * stacks;
            double legendaryWeight = legendaryWeightPerStackSquared * stacks * stacks;
            double totalWeight = commonWeight + uncommonWeight + legendaryWeight;
            if (selectedWeight == 0)
            {
                return commonWeight / totalWeight;
            }

            return selectedWeight == 1
                ? uncommonWeight / totalWeight
                : legendaryWeight / totalWeight;
        }
    }
}
