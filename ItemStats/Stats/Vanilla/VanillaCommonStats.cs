using System;
using RoR2;
using static ItemStats.Stats.VanillaStatRegistrar;

namespace ItemStats.Stats
{
    internal static class VanillaCommonStats
    {
        public static void Register(VanillaStatRegistrar stats)
        {
            RegisterTougherTimes(stats);
            RegisterBossDamageBonus(stats);
            RegisterSecondarySkillMagazine(stats);
            RegisterFlatHealth(stats);
            RegisterFirework(stats);
            RegisterMushroom(stats);
            RegisterHealWhileSafe(stats);
            RegisterCrowbar(stats);
            RegisterFragileDamageBonus(stats);
            RegisterSprintBonus(stats);
            RegisterNearbyDamageBonus(stats);
            RegisterIgniteOnKill(stats);
            RegisterCritGlasses(stats);
            RegisterMedkit(stats);
            RegisterAttackSpeedAndMoveSpeed(stats);
            RegisterTooth(stats);
            RegisterOutOfCombatArmor(stats);
            RegisterHoof(stats);
            RegisterPersonalShield(stats);
            RegisterHealingPotion(stats);
            RegisterArmorPlate(stats);
            RegisterTreasureCache(stats);
            RegisterSyringe(stats);
            RegisterStickyBomb(stats);
            RegisterStunChanceOnHit(stats);
            RegisterBarrierOnKill(stats);
            RegisterBleedOnHit(stats);
            RegisterWardOnLevel(stats);
            RegisterGoldOnHurt(stats);

            RegisterExpansionItems(stats);
        }

        private static void RegisterTougherTimes(VanillaStatRegistrar stats)
        {
            const string catalogName = "Bear";
            const double baseBlockChance = 0.15d;
            const double blockChancePerStack = 0.15d;

            stats.Add(
                catalogName,
                Percent(
                    "Block chance: ",
                    stacks => VanillaFormula.Hyperbolic(
                        baseBlockChance,
                        blockChancePerStack,
                        stacks)));
        }

        private static void RegisterExpansionItems(VanillaStatRegistrar stats)
        {
            RegisterSpeedBoostPickup(stats);
            RegisterAttackSpeedPerNearbyAllyOrEnemy(stats);
            RegisterIncreaseDamageOnMultiKill(stats);
            RegisterDelayedDamage(stats);
            RegisterBarrierOnCooldown(stats);
            RegisterCritAtLowerElevation(stats);
        }

        private static void RegisterCritAtLowerElevation(VanillaStatRegistrar stats)
        {
            const string catalogName = "CritAtLowerElevation";

            const double maximumCritChanceAndDamageParameter1 = 0.1d;

            stats.Add(catalogName, Percent("Maximum crit chance and damage: ", n => maximumCritChanceAndDamageParameter1 * n));
        }

        private static void RegisterBarrierOnCooldown(VanillaStatRegistrar stats)
        {
            const string catalogName = "BarrierOnCooldown";

            const double barrierPerCooldownParameter1 = 0.0075d;
            const double barrierPerCooldownParameter2 = 0.0025d;

            stats.Add(catalogName, Percent("Barrier per cooldown: ", n => barrierPerCooldownParameter1 + barrierPerCooldownParameter2 * n));
        }

        private static void RegisterDelayedDamage(VanillaStatRegistrar stats)
        {
            const string catalogName = "DelayedDamage";

            const double damageInstancesParameter1 = 2d;
            const double damageReductionPerInstanceParameter1 = 0.1d;

            stats.Add(catalogName,
            Number("Damage instances: ", n => damageInstancesParameter1 + n),
            Percent("Damage reduction per instance: ", n => damageReductionPerInstanceParameter1));
        }

        private static void RegisterIncreaseDamageOnMultiKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "IncreaseDamageOnMultiKill";

            const double damagePerKillParameter1 = 0.025d;
            const double damagePerKillParameter2 = 0.01d;
            const double maximumStacksParameter1 = 5d;

            stats.Add(catalogName,
            Percent("Damage per kill: ", n => damagePerKillParameter1 + damagePerKillParameter2 * n),
            Number("Maximum stacks: ", n => maximumStacksParameter1 + maximumStacksParameter1 * n));
        }

        private static void RegisterAttackSpeedPerNearbyAllyOrEnemy(VanillaStatRegistrar stats)
        {
            const string catalogName = "AttackSpeedPerNearbyAllyOrEnemy";

            const double attackSpeedPerNearbyUnitParameter1 = 0.065d;
            const double attackSpeedPerNearbyUnitParameter2 = 0.035d;
            const double maximumBuffCountParameter1 = 2d;

            stats.Add(catalogName,
            Percent("Attack speed per nearby unit: ", n => attackSpeedPerNearbyUnitParameter1 + attackSpeedPerNearbyUnitParameter2 * n),
            Number("Maximum buff count: ", n => maximumBuffCountParameter1 + n));
        }

        private static void RegisterSpeedBoostPickup(VanillaStatRegistrar stats)
        {
            const string catalogName = "SpeedBoostPickup";

            const double maximumBuffsParameter1 = 3d;
            const double maximumMovementSpeedParameter1 = 0.36d;
            const double orbIntervalParameter1 = 10d;
            const double orbIntervalParameter2 = 1d;
            const double orbIntervalParameter3 = 3d;
            const double orbIntervalParameter4 = 2d;
            const double orbIntervalParameter5 = 8d;

            stats.Add(catalogName,
            Number("Maximum buffs: ", n => maximumBuffsParameter1 * n),
            Percent("Maximum movement speed: ", n => maximumMovementSpeedParameter1 * n),
            Seconds("Orb interval: ", n => orbIntervalParameter1 - (orbIntervalParameter2 - orbIntervalParameter3 / (n + orbIntervalParameter4)) * orbIntervalParameter5));
        }

        private static void RegisterWardOnLevel(VanillaStatRegistrar stats)
        {
            const string catalogName = "WardOnLevel";

            const double warbannerRadiusParameter1 = 8d;

            stats.Add(catalogName, Meters("Warbanner radius: ", n => warbannerRadiusParameter1 + warbannerRadiusParameter1 * n));
        }

        private static void RegisterBleedOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "BleedOnHit";

            const double bleedChanceAtProc10Parameter1 = 0.1d;

            stats.Add(catalogName, Percent("Bleed chance at proc 1.0: ", n => bleedChanceAtProc10Parameter1 * n));
        }

        private static void RegisterBarrierOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "BarrierOnKill";

            const double barrierOnKillParameter1 = 15d;

            stats.Add(catalogName, Health("Barrier on kill: ", n => barrierOnKillParameter1 * n));
        }

        private static void RegisterStunChanceOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "StunChanceOnHit";

            const double stunChanceAtProc10Parameter1 = 0.05d;

            stats.Add(catalogName,
            Percent("Stun chance at proc 1.0: ", n => VanillaFormula.Hyperbolic(stunChanceAtProc10Parameter1, stunChanceAtProc10Parameter1, n)));
        }

        private static void RegisterStickyBomb(VanillaStatRegistrar stats)
        {
            const string catalogName = "StickyBomb";

            const double bombChanceAtProc10Parameter1 = 0.05d;
            const double explosionRadiusParameter1 = 10d;

            stats.Add(catalogName,
            Percent("Bomb chance at proc 1.0: ", n => bombChanceAtProc10Parameter1 * n),
            Meters("Explosion radius: ", n => explosionRadiusParameter1));
        }

        private static void RegisterSyringe(VanillaStatRegistrar stats)
        {
            const string catalogName = "Syringe";

            const double attackSpeedParameter1 = 0.15d;

            stats.Add(catalogName, Percent("Attack speed: ", n => attackSpeedParameter1 * n));
        }

        private static void RegisterTreasureCache(VanillaStatRegistrar stats)
        {
            const string catalogName = "TreasureCache";

            stats.Add(catalogName, Number("Key charges: ", n => n));
        }

        private static void RegisterArmorPlate(VanillaStatRegistrar stats)
        {
            const string catalogName = "ArmorPlate";

            const double flatDamageReductionParameter1 = 5d;

            stats.Add(catalogName, Number("Flat damage reduction: ", n => flatDamageReductionParameter1 * n));
        }

        private static void RegisterHealingPotion(VanillaStatRegistrar stats)
        {
            const string catalogName = "HealingPotion";

            stats.Add(catalogName, Number("Charges: ", n => n));
        }

        private static void RegisterPersonalShield(VanillaStatRegistrar stats)
        {
            const string catalogName = "PersonalShield";

            const double shieldParameter1 = 0.08d;

            stats.Add(catalogName, Percent("Shield: ", n => shieldParameter1 * n));
        }

        private static void RegisterHoof(VanillaStatRegistrar stats)
        {
            const string catalogName = "Hoof";

            const double movementSpeedParameter1 = 0.14d;

            stats.Add(catalogName, Percent("Movement speed: ", n => movementSpeedParameter1 * n));
        }

        private static void RegisterOutOfCombatArmor(VanillaStatRegistrar stats)
        {
            const string catalogName = "OutOfCombatArmor";

            const double armorWhileSafeParameter1 = 100d;

            stats.Add(catalogName, Number("Armor while safe: ", n => armorWhileSafeParameter1 * n));
        }

        private static void RegisterTooth(VanillaStatRegistrar stats)
        {
            const string catalogName = "Tooth";

            const double maximumHealthHealingParameter1 = 0.02d;

            stats.Add(catalogName, Percent("Maximum-health healing: ", n => maximumHealthHealingParameter1 * n));
        }

        private static void RegisterAttackSpeedAndMoveSpeed(VanillaStatRegistrar stats)
        {
            const string catalogName = "AttackSpeedAndMoveSpeed";

            const double attackSpeedParameter1 = 0.075d;
            const double movementSpeedParameter1 = 0.07d;

            stats.Add(catalogName,
            Percent("Attack speed: ", n => attackSpeedParameter1 * n),
            Percent("Movement speed: ", n => movementSpeedParameter1 * n));
        }

        private static void RegisterMedkit(VanillaStatRegistrar stats)
        {
            const string catalogName = "Medkit";

            const double maximumHealthHealingParameter1 = 0.05d;

            stats.Add(catalogName, Percent("Maximum-health healing: ", n => maximumHealthHealingParameter1 * n));
        }

        private static void RegisterCritGlasses(VanillaStatRegistrar stats)
        {
            const string catalogName = "CritGlasses";

            const double criticalChanceParameter1 = 0.1d;

            stats.Add(catalogName, Percent("Critical chance: ", n => criticalChanceParameter1 * n));
        }

        private static void RegisterIgniteOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "IgniteOnKill";

            const double totalBurnDamageParameter1 = 2.25d;
            const double totalBurnDamageParameter2 = 0.75d;
            const double burnDurationParameter1 = 1.5d;
            const double explosionRadiusParameter1 = 8d;
            const double explosionRadiusParameter2 = 4d;

            stats.Add(catalogName,
            Percent("Total burn damage: ", n => totalBurnDamageParameter1 + totalBurnDamageParameter2 * n),
            Seconds("Burn duration: ", n => burnDurationParameter1 + burnDurationParameter1 * n),
            Meters("Explosion radius: ", n => explosionRadiusParameter1 + explosionRadiusParameter2 * n));
        }

        private static void RegisterNearbyDamageBonus(VanillaStatRegistrar stats)
        {
            const string catalogName = "NearbyDamageBonus";

            const double bonusDamageParameter1 = 0.2d;

            stats.Add(catalogName, Percent("Bonus damage: ", n => bonusDamageParameter1 * n));
        }

        private static void RegisterSprintBonus(VanillaStatRegistrar stats)
        {
            const string catalogName = "SprintBonus";

            const double sprintSpeedBonusParameter1 = 0.25d;

            stats.Add(catalogName, Percent("Sprint speed bonus: ", n => sprintSpeedBonusParameter1 * n));
        }

        private static void RegisterFragileDamageBonus(VanillaStatRegistrar stats)
        {
            const string catalogName = "FragileDamageBonus";

            const double bonusDamageParameter1 = 0.2d;

            stats.Add(catalogName, Percent("Bonus damage: ", n => bonusDamageParameter1 * n));
        }

        private static void RegisterCrowbar(VanillaStatRegistrar stats)
        {
            const string catalogName = "Crowbar";

            const double bonusDamageParameter1 = 0.75d;

            stats.Add(catalogName, Percent("Bonus damage: ", n => bonusDamageParameter1 * n));
        }

        private static void RegisterHealWhileSafe(VanillaStatRegistrar stats)
        {
            const string catalogName = "HealWhileSafe";

            const double baseRegenerationParameter1 = 3d;

            stats.Add(catalogName, Number("Base regeneration: ", n => baseRegenerationParameter1 * n));
        }

        private static void RegisterMushroom(VanillaStatRegistrar stats)
        {
            const string catalogName = "Mushroom";

            const double healingPerSecondParameter1 = 0.0225d;
            const double radiusParameter1 = 1.5d;

            stats.Add(catalogName,
            Percent("Healing per second: ", n => healingPerSecondParameter1 + healingPerSecondParameter1 * n),
            Meters("Radius: ", n => radiusParameter1 + radiusParameter1 * n));
        }

        private static void RegisterFirework(VanillaStatRegistrar stats)
        {
            const string catalogName = "Firework";

            const double fireworksParameter1 = 4d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Number("Fireworks: ", n => fireworksParameter1 + fireworksParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterFlatHealth(VanillaStatRegistrar stats)
        {
            const string catalogName = "FlatHealth";

            const double maximumHealthParameter1 = 25d;

            stats.Add(catalogName, Health("Maximum health: ", n => maximumHealthParameter1 * n));
        }

        private static void RegisterSecondarySkillMagazine(VanillaStatRegistrar stats)
        {
            const string catalogName = "SecondarySkillMagazine";

            stats.Add(catalogName, Number("Extra secondary charges: ", n => n));
        }

        private static void RegisterBossDamageBonus(VanillaStatRegistrar stats)
        {
            const string catalogName = "BossDamageBonus";

            const double bonusDamageParameter1 = 0.2d;

            stats.Add(catalogName, Percent("Bonus damage: ", n => bonusDamageParameter1 * n));
        }

        private static void RegisterGoldOnHurt(VanillaStatRegistrar stats)
        {
            const string catalogName = "GoldOnHurt";
            const double baseGoldPerStack = 3d;
            const double defaultDifficultyCoefficient = 1d;

            stats.Add(
                catalogName,
                ContextNumber(
                    "Gold gained: ",
                    context => Math.Floor(
                        baseGoldPerStack *
                        context.StackCount *
                        (Run.instance == null
                            ? defaultDifficultyCoefficient
                            : Run.instance.difficultyCoefficient))));
        }
    }
}
