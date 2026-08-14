using System;
using static BetterLog.Stats.VanillaStatRegistrar;

namespace BetterLog.Stats
{
    internal static class VanillaLegendaryStats
    {
        public static void Register(VanillaStatRegistrar stats)
        {
            RegisterClover(stats);
            RegisterBarrierOnOverHeal(stats);
            RegisterAlienHead(stats);
            RegisterImmuneToDebuff(stats);
            RegisterRandomEquipmentTrigger(stats);
            RegisterKillEliteFrenzy(stats);
            RegisterBehemoth(stats);
            RegisterDagger(stats);
            RegisterCaptainDefenseMatrix(stats);
            RegisterExtraLife(stats);
            RegisterIcicle(stats);
            RegisterBoostAllStats(stats);
            RegisterFallBoots(stats);
            RegisterGhostOnKill(stats);
            RegisterUtilitySkillMagazine(stats);
            RegisterPlant(stats);
            RegisterCritDamage(stats);
            RegisterMoreMissile(stats);
            RegisterIncreaseHealing(stats);
            RegisterLaserTurbine(stats);
            RegisterMeteorAttackOnHighDamage(stats);
            RegisterBounceNearby(stats);
            RegisterArmorReductionOnHit(stats);
            RegisterItemDropChanceOnKill(stats);
            RegisterTalisman(stats);
            RegisterDroneWeapons(stats);
            RegisterPermanentDebuffOnHit(stats);
            RegisterShockNearby(stats);
            RegisterHeadHunter(stats);
            RegisterNovaOnHeal(stats);

            RegisterExpansionItems(stats);
        }

        private static void RegisterClover(VanillaStatRegistrar stats)
        {
            const string catalogName = "Clover";
            const double luckPerStack = 1d;

            stats.Add(
                catalogName,
                Number("Luck: ", stacks => luckPerStack * stacks));
        }

        private static void RegisterExpansionItems(VanillaStatRegistrar stats)
        {
            RegisterStunAndPierce(stats);
            RegisterBarrageOnBoss(stats);
            RegisterDuplicator(stats);
            RegisterPhysicsProjectile(stats);
            RegisterSharedSuffering(stats);
        }

        private static void RegisterSharedSuffering(VanillaStatRegistrar stats)
        {
            const string catalogName = "SharedSuffering";

            const double maximumInfectionsParameter1 = 2d;
            const double networkedDamageParameter1 = 0.45d;
            const double procCoefficientParameter1 = 0d;

            stats.Add(catalogName,
            Number("Maximum infections: ", n => maximumInfectionsParameter1 + maximumInfectionsParameter1 * n),
            Percent("Networked damage: ", n => networkedDamageParameter1),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterPhysicsProjectile(VanillaStatRegistrar stats)
        {
            const string catalogName = "PhysicsProjectile";

            const double friendDamageParameter1 = 4d;
            const double respawnCooldownParameter1 = 30d;

            stats.Add(catalogName,
            Percent("Friend damage: ", n => friendDamageParameter1 * n),
            Seconds("Respawn cooldown: ", n => respawnCooldownParameter1));
        }

        private static void RegisterDuplicator(VanillaStatRegistrar stats)
        {
            const string catalogName = "Duplicator";

            const double temporaryItemDurationBonusParameter1 = 10d;

            stats.Add(catalogName, Seconds("Temporary item duration bonus: ", n => temporaryItemDurationBonusParameter1 * n));
        }

        private static void RegisterBarrageOnBoss(VanillaStatRegistrar stats)
        {
            const string catalogName = "BarrageOnBoss";

            const double maximumHealthDamageParameter1 = 0.025d;
            const double maximumMissilesParameter1 = 15d;
            const double maximumMissilesParameter2 = 5d;

            stats.Add(catalogName,
            Percent("Maximum-health damage: ", n => maximumHealthDamageParameter1 * n),
            Number("Maximum missiles: ", n => maximumMissilesParameter1 + maximumMissilesParameter2 * n));
        }

        private static void RegisterStunAndPierce(VanillaStatRegistrar stats)
        {
            const string catalogName = "StunAndPierce";

            const double procChanceAtProc10Parameter1 = 0.15d;
            const double damageParameter1 = 0.3d;
            const double procCoefficientParameter1 = 0.2d;

            stats.Add(catalogName,
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
            Percent("Damage: ", n => damageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterHeadHunter(VanillaStatRegistrar stats)
        {
            const string catalogName = "HeadHunter";

            const double eliteBuffDurationParameter1 = 3d;
            const double eliteBuffDurationParameter2 = 5d;

            stats.Add(catalogName, Seconds("Elite buff duration: ", n => eliteBuffDurationParameter1 + eliteBuffDurationParameter2 * n));
        }

        private static void RegisterShockNearby(VanillaStatRegistrar stats)
        {
            const string catalogName = "ShockNearby";

            const double maximumTargetsParameter1 = 1d;
            const double maximumTargetsParameter2 = 2d;
            const double procCoefficientParameter1 = 0.3d;

            stats.Add(catalogName,
            Number("Maximum targets: ", n => maximumTargetsParameter1 + maximumTargetsParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterPermanentDebuffOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "PermanentDebuffOnHit";

            const double armorReducedOnHitParameter1 = 2d;

            stats.Add(catalogName, Number("Armor reduced on hit: ", n => armorReducedOnHitParameter1 * n));
        }

        private static void RegisterDroneWeapons(VanillaStatRegistrar stats)
        {
            const string catalogName = "DroneWeapons";

            const double droneAttackSpeedAndCooldownParameter1 = 0.25d;

            stats.Add(catalogName, Percent("Drone attack speed and cooldown: ", n => droneAttackSpeedAndCooldownParameter1 * n));
        }

        private static void RegisterTalisman(VanillaStatRegistrar stats)
        {
            const string catalogName = "Talisman";

            const double cooldownReductionOnKillParameter1 = 2d;

            stats.Add(catalogName, Seconds("Cooldown reduction on kill: ", n => cooldownReductionOnKillParameter1 + cooldownReductionOnKillParameter1 * n));
        }

        private static void RegisterItemDropChanceOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "ItemDropChanceOnKill";

            const double largeMonsterDropChanceParameter1 = 1d;
            const double eliteDropChanceParameter1 = 0.04d;
            const double eliteDropChanceParameter2 = 0.01d;

            stats.Add(catalogName,
            Percent("Large monster drop chance: ", n => largeMonsterDropChanceParameter1),
            Percent("Elite drop chance: ", n => eliteDropChanceParameter1 + eliteDropChanceParameter2 * n));
        }

        private static void RegisterArmorReductionOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "ArmorReductionOnHit";

            const double debuffDurationParameter1 = 8d;
            const double buildupDurationParameter1 = 2d;

            stats.Add(catalogName,
            Seconds("Debuff duration: ", n => debuffDurationParameter1 * n),
            Seconds("Buildup duration: ", n => buildupDurationParameter1));
        }

        private static void RegisterBounceNearby(VanillaStatRegistrar stats)
        {
            const string catalogName = "BounceNearby";

            const double hookChanceAtProc10Parameter1 = 0.2d;
            const double radiusParameter1 = 30d;
            const double procCoefficientParameter1 = 0.33d;

            stats.Add(catalogName,
            Percent("Hook chance at proc 1.0: ", n => VanillaFormula.Hyperbolic(hookChanceAtProc10Parameter1, hookChanceAtProc10Parameter1, n)),
            Percent("Hook damage: ", n => n),
            Meters("Radius: ", n => radiusParameter1),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterMeteorAttackOnHighDamage(VanillaStatRegistrar stats)
        {
            const string catalogName = "MeteorAttackOnHighDamage";

            const double extraProcChanceParameter1 = 0.03d;
            const double extraProcChanceParameter2 = 0.75d;
            const double extraDamageParameter1 = 1d;
            const double extraDamageParameter2 = 0.5d;
            const double extraDamageParameter3 = 75d;
            const double procCoefficientParameter1 = 0.5d;

            stats.Add(catalogName,
            Percent("Extra proc chance: ", n => Math.Min(extraProcChanceParameter1 * n, extraProcChanceParameter2)),
            Percent("Extra damage: ", n => Math.Min(extraDamageParameter1 + extraDamageParameter2 * n, extraDamageParameter3)),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterLaserTurbine(VanillaStatRegistrar stats)
        {
            const string catalogName = "LaserTurbine";

            const double piercingDamageParameter1 = 3d;
            const double explosionDamageParameter1 = 10d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Piercing damage: ", n => piercingDamageParameter1 * n),
            Percent("Explosion damage: ", n => explosionDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterIncreaseHealing(VanillaStatRegistrar stats)
        {
            const string catalogName = "IncreaseHealing";

            stats.Add(catalogName, Percent("Bonus healing: ", n => n));
        }

        private static void RegisterMoreMissile(VanillaStatRegistrar stats)
        {
            const string catalogName = "MoreMissile";

            const double bonusMissileDamageParameter1 = -0.5d;
            const double bonusMissileDamageParameter2 = 0.5d;

            stats.Add(catalogName, Percent("Bonus missile damage: ", n => bonusMissileDamageParameter1 + bonusMissileDamageParameter2 * n));
        }

        private static void RegisterCritDamage(VanillaStatRegistrar stats)
        {
            const string catalogName = "CritDamage";

            stats.Add(catalogName, Percent("Bonus critical damage: ", n => n));
        }

        private static void RegisterPlant(VanillaStatRegistrar stats)
        {
            const string catalogName = "Plant";

            const double healingRadiusParameter1 = 5d;

            stats.Add(catalogName, Meters("Healing radius: ", n => healingRadiusParameter1 + healingRadiusParameter1 * n));
        }

        private static void RegisterUtilitySkillMagazine(VanillaStatRegistrar stats)
        {
            const string catalogName = "UtilitySkillMagazine";

            const double extraUtilityChargesParameter1 = 2d;
            const double utilityCooldownReductionParameter1 = 0.33d;

            stats.Add(catalogName,
            Number("Extra utility charges: ", n => extraUtilityChargesParameter1 * n),
            Percent("Utility cooldown reduction: ", n => utilityCooldownReductionParameter1));
        }

        private static void RegisterGhostOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "GhostOnKill";

            const double spawnChanceParameter1 = 0.07d;
            const double ghostDurationParameter1 = 30d;

            stats.Add(catalogName,
            Percent("Spawn chance: ", n => spawnChanceParameter1),
            Seconds("Ghost duration: ", n => ghostDurationParameter1 * n));
        }

        private static void RegisterFallBoots(VanillaStatRegistrar stats)
        {
            const string catalogName = "FallBoots";

            const double rechargeTimeParameter1 = 10d;
            const double rechargeTimeParameter2 = 0.5d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Seconds("Recharge time: ", n => VanillaFormula.ExponentialCooldown(rechargeTimeParameter1, rechargeTimeParameter2, n)),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterBoostAllStats(VanillaStatRegistrar stats)
        {
            const string catalogName = "BoostAllStats";

            const double maximumBuffsParameter1 = 4d;
            const double maximumBonusStatsParameter1 = 0.16d;

            stats.Add(catalogName,
            Number("Maximum buffs: ", n => maximumBuffsParameter1 * n),
            Percent("Maximum bonus stats: ", n => maximumBonusStatsParameter1 * n));
        }

        private static void RegisterIcicle(VanillaStatRegistrar stats)
        {
            const string catalogName = "Icicle";

            const double maximumRadiusParameter1 = 6d;
            const double maximumRadiusParameter2 = 12d;
            const double maximumKillStacksParameter1 = 6d;
            const double procCoefficientParameter1 = 0.2d;

            stats.Add(catalogName,
            Meters("Maximum radius: ", n => maximumRadiusParameter1 + maximumRadiusParameter2 * n),
            Number("Maximum kill stacks: ", n => maximumKillStacksParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterExtraLife(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExtraLife";

            stats.Add(catalogName, Number("Revives: ", n => n));
        }

        private static void RegisterCaptainDefenseMatrix(VanillaStatRegistrar stats)
        {
            const string catalogName = "CaptainDefenseMatrix";

            stats.Add(catalogName, Number("Projectiles blocked: ", n => n));
        }

        private static void RegisterDagger(VanillaStatRegistrar stats)
        {
            const string catalogName = "Dagger";

            const double daggerDamageParameter1 = 1.5d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Dagger damage: ", n => daggerDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterBehemoth(VanillaStatRegistrar stats)
        {
            const string catalogName = "Behemoth";

            const double explosionRadiusParameter1 = 1.5d;
            const double explosionRadiusParameter2 = 2.5d;
            const double procCoefficientParameter1 = 0d;

            stats.Add(catalogName,
            Meters("Explosion radius: ", n => explosionRadiusParameter1 + explosionRadiusParameter2 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterKillEliteFrenzy(VanillaStatRegistrar stats)
        {
            const string catalogName = "KillEliteFrenzy";

            const double frenzyDurationParameter1 = 4d;

            stats.Add(catalogName, Seconds("Frenzy duration: ", n => frenzyDurationParameter1 * n));
        }

        private static void RegisterRandomEquipmentTrigger(VanillaStatRegistrar stats)
        {
            const string catalogName = "RandomEquipmentTrigger";

            stats.Add(catalogName, Number("Random effects: ", n => n));
        }

        private static void RegisterImmuneToDebuff(VanillaStatRegistrar stats)
        {
            const string catalogName = "ImmuneToDebuff";

            stats.Add(catalogName, Number("Debuffs blocked: ", n => n));
        }

        private static void RegisterAlienHead(VanillaStatRegistrar stats)
        {
            const string catalogName = "AlienHead";

            const double cooldownReductionParameter1 = 0.25d;

            stats.Add(catalogName,
            Percent("Cooldown reduction: ", n => VanillaFormula.Exponential(cooldownReductionParameter1, cooldownReductionParameter1, n)));
        }

        private static void RegisterBarrierOnOverHeal(VanillaStatRegistrar stats)
        {
            const string catalogName = "BarrierOnOverHeal";

            const double healingConvertedToBarrierParameter1 = 0.5d;

            stats.Add(catalogName, Percent("Healing converted to barrier: ", n => healingConvertedToBarrierParameter1 * n));
        }

        private static void RegisterNovaOnHeal(VanillaStatRegistrar stats)
        {
            const string catalogName = "NovaOnHeal";
            const double healingStoredPerStack = 1d;
            const double procCoefficient = 0.2d;

            stats.Add(
                catalogName,
                Percent("Healing stored: ", stacks => healingStoredPerStack * stacks),
                Proc("Proc coefficient: ", procCoefficient));
        }
    }
}
