using System;
using static ItemStats.Stats.VanillaStatRegistrar;

namespace ItemStats.Stats
{
    internal static class VanillaBossLunarVoidStats
    {
        public static void Register(VanillaStatRegistrar stats)
        {
            RegisterBoss(stats);
            RegisterLunar(stats);
            RegisterVoid(stats);
            RegisterSpecial(stats);
        }

        private static void RegisterBoss(VanillaStatRegistrar stats)
        {
            RegisterLightningStrikeOnHit(stats);
            RegisterMinorConstructOnKill(stats);
            RegisterRoboBallBuddy(stats);
            RegisterNovaOnLowHealth(stats);
            RegisterTitanGoldDuringTP(stats);
            RegisterShinyPearl(stats);
            RegisterSprintWisp(stats);
            RegisterSiphonOnLowHealth(stats);
            RegisterFireballsOnHit(stats);
            RegisterPearl(stats);
            RegisterParentEgg(stats);
            RegisterBeetleGland(stats);
            RegisterBleedOnHitAndExplode(stats);
            RegisterKnurl(stats);
            RegisterExtraEquipment(stats);
            RegisterShockDamageAura(stats);
            RegisterPowerPyramid(stats);
            RegisterPowerCube(stats);
            RegisterPowerOrbSphere(stats);
        }

        private static void RegisterLunar(VanillaStatRegistrar stats)
        {
            RegisterLunarTrinket(stats);
            RegisterGoldOnHit(stats);
            RegisterRepeatHeal(stats);
            RegisterMonstersOnShrineUse(stats);
            RegisterLunarSun(stats);
            RegisterLunarSpecialReplacement(stats);
            RegisterRandomlyLunar(stats);
            RegisterFocusConvergence(stats);
            RegisterAutoCastEquipment(stats);
            RegisterLunarSecondaryReplacement(stats);
            RegisterHalfAttackSpeedHalfCooldowns(stats);
            RegisterRandomDamageZone(stats);
            RegisterLunarBadLuck(stats);
            RegisterShapedGlass(stats);
            RegisterHalfSpeedDoubleHealth(stats);
            RegisterLunarUtilityReplacement(stats);
            RegisterShieldOnly(stats);
            RegisterLunarPrimaryReplacement(stats);
            RegisterOnLevelUpFreeUnlock(stats);
            RegisterTransferDebuffOnHit(stats);
        }

        private static void RegisterShapedGlass(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarDagger";
            const double damageMultiplierPerStack = 2d;
            const double healthMultiplierPerStack = 0.5d;

            stats.Add(
                catalogName,
                Multiplier(
                    "Damage: ",
                    stacks => Math.Pow(damageMultiplierPerStack, stacks)),
                Multiplier(
                    "Maximum health: ",
                    stacks => Math.Pow(healthMultiplierPerStack, stacks)));
        }

        private static void RegisterVoid(VanillaStatRegistrar stats)
        {
            RegisterCloverVoid(stats);
            RegisterTreasureCacheVoid(stats);
            RegisterCritGlassesVoid(stats);
            RegisterEquipmentMagazineVoid(stats);
            RegisterBleedOnHitVoid(stats);
            RegisterVoidMegaCrabItem(stats);
            RegisterMissileVoid(stats);
            RegisterExtraLifeVoid(stats);
            RegisterChainLightningVoid(stats);
            RegisterBearVoid(stats);
            RegisterElementalRingVoid(stats);
            RegisterSlowOnHitVoid(stats);
            RegisterExplodeOnDeathVoid(stats);
            RegisterMushroomVoid(stats);
        }

        private static void RegisterSpecial(VanillaStatRegistrar stats)
        {
            RegisterFragileDamageBonusConsumed(stats);
            RegisterHealingPotionConsumed(stats);
            RegisterTonicAffliction(stats);
            RegisterCookedSteak(stats);
            RegisterBonusHealthBoost(stats);
            RegisterStew(stats);
            RegisterUltimateMeal(stats);
            RegisterWyrmOnHit(stats);
            RegisterScrapWhite(stats);
            RegisterScrapGreen(stats);
            RegisterRegeneratingScrap(stats);
            RegisterScrapRed(stats);
            RegisterScrapYellow(stats);
        }

        private static void RegisterUltimateMeal(VanillaStatRegistrar stats)
        {
            const string catalogName = "UltimateMeal";
            const double luckPerStack = 2d;

            stats.Add(catalogName, Number("Luck: ", stacks => luckPerStack * stacks));
        }

        private static void RegisterStew(VanillaStatRegistrar stats)
        {
            const string catalogName = "Stew";

            const double baseRegenerationPerStack = 2.5d;

            stats.Add(
                catalogName,
                Number("Base regeneration: ", stacks => baseRegenerationPerStack * stacks));
        }

        private static void RegisterBonusHealthBoost(VanillaStatRegistrar stats)
        {
            const string catalogName = "BonusHealthBoost";

            const double baseBonus = 0.35d;
            const double bonusPerStack = 0.15d;

            stats.Add(
                catalogName,
                Percent("Non-level health: ", stacks => baseBonus + bonusPerStack * stacks),
                Percent("Non-level regeneration: ", stacks => baseBonus + bonusPerStack * stacks));
        }

        private static void RegisterCookedSteak(VanillaStatRegistrar stats)
        {
            const string catalogName = "CookedSteak";

            const double flatHealthPerStack = 50d;
            const double bonusHealthPerStack = 0.05d;

            stats.Add(
                catalogName,
                Health("Flat health: ", stacks => flatHealthPerStack * stacks),
                Percent("Bonus health: ", stacks => bonusHealthPerStack * stacks));
        }

        private static void RegisterTonicAffliction(VanillaStatRegistrar stats)
        {
            const string catalogName = "TonicAffliction";

            const double allStatPenaltyParameter1 = -0.05d;

            stats.Add(catalogName,
            Percent("All-stat penalty: ", n => allStatPenaltyParameter1 * n),
            Number("Affliction stacks: ", n => n));
        }

        private static void RegisterHealingPotionConsumed(VanillaStatRegistrar stats)
        {
            const string catalogName = "HealingPotionConsumed";

            stats.Add(catalogName, Number("Consumed elixirs: ", n => n));
        }

        private static void RegisterFragileDamageBonusConsumed(VanillaStatRegistrar stats)
        {
            const string catalogName = "FragileDamageBonusConsumed";

            stats.Add(catalogName, Number("Broken watches: ", n => n));
        }

        private static void RegisterMushroomVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "MushroomVoid";

            const double healingWhileSprintingParameter1 = 0.02d;

            stats.Add(catalogName, Percent("Healing while sprinting: ", n => healingWhileSprintingParameter1 * n));
        }

        private static void RegisterExplodeOnDeathVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExplodeOnDeathVoid";

            const double firstHitExplosionDamageParameter1 = 2.6d;
            const double explosionRadiusParameter1 = 12d;
            const double explosionRadiusParameter2 = 2.4d;
            const double explosionRadiusParameter3 = 1d;

            stats.Add(catalogName,
            Percent("First-hit explosion damage: ", n => firstHitExplosionDamageParameter1 * n),
            Meters("Explosion radius: ", n => explosionRadiusParameter1 + explosionRadiusParameter2 * (n - explosionRadiusParameter3)));
        }

        private static void RegisterSlowOnHitVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "SlowOnHitVoid";

            const double rootChanceAtProc10Parameter1 = 0.05d;

            stats.Add(catalogName, Percent("Root chance at proc 1.0: ", n => VanillaFormula.Hyperbolic(rootChanceAtProc10Parameter1, rootChanceAtProc10Parameter1, n)));
        }

        private static void RegisterElementalRingVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "ElementalRingVoid";

            const double blackHoleDamageParameter1 = 1d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Black-hole damage: ", n => blackHoleDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterBearVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "BearVoid";

            const double rechargeTimeParameter1 = 15d;
            const double rechargeTimeParameter2 = 0.9d;
            const double rechargeTimeParameter3 = 1d;

            stats.Add(catalogName, Seconds("Recharge time: ", n => rechargeTimeParameter1 * Math.Pow(rechargeTimeParameter2, n - rechargeTimeParameter3)));
        }

        private static void RegisterChainLightningVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "ChainLightningVoid";

            const double procChanceAtProc10Parameter1 = 0.25d;
            const double totalHitsParameter1 = 3d;
            const double procCoefficientParameter1 = 0.2d;

            stats.Add(catalogName,
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
            Number("Total hits: ", n => totalHitsParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterExtraLifeVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExtraLifeVoid";

            stats.Add(catalogName, Number("Revives: ", n => n));
        }

        private static void RegisterMissileVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "MissileVoid";

            const double missileDamageParameter1 = 0.4d;
            const double procCoefficientParameter1 = 0.2d;

            stats.Add(catalogName,
            Percent("Missile damage: ", n => missileDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterVoidMegaCrabItem(VanillaStatRegistrar stats)
        {
            const string catalogName = "VoidMegaCrabItem";

            const double rechargeTimeParameter1 = 60d;

            stats.Add(catalogName,
            Number("Maximum allies: ", n => n),
            Seconds("Recharge time: ", n => rechargeTimeParameter1 / n));
        }

        private static void RegisterBleedOnHitVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "BleedOnHitVoid";

            const double collapseChanceAtProc10Parameter1 = 0.1d;

            stats.Add(catalogName, Percent("Collapse chance at proc 1.0: ", n => collapseChanceAtProc10Parameter1 * n));
        }

        private static void RegisterEquipmentMagazineVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "EquipmentMagazineVoid";

            const double specialCooldownReductionParameter1 = 0.33d;

            stats.Add(catalogName,
            Number("Extra special charges: ", n => n),
            Percent("Special cooldown reduction: ", n => specialCooldownReductionParameter1));
        }

        private static void RegisterCritGlassesVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "CritGlassesVoid";

            const double instantKillChanceAtProc10Parameter1 = 0.005d;

            stats.Add(catalogName, Percent("Instant-kill chance at proc 1.0: ", n => instantKillChanceAtProc10Parameter1 * n));
        }

        private static void RegisterTreasureCacheVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "TreasureCacheVoid";

            stats.Add(catalogName, Number("Key charges: ", n => n));
        }

        private static void RegisterCloverVoid(VanillaStatRegistrar stats)
        {
            const string catalogName = "CloverVoid";

            const double stacksUpgradedPerStageParameter1 = 3d;

            stats.Add(catalogName, Number("Stacks upgraded per stage: ", n => stacksUpgradedPerStageParameter1 * n));
        }

        private static void RegisterLunarPrimaryReplacement(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarPrimaryReplacement";

            const double skillChargesParameter1 = 12d;
            const double rechargeTimeParameter1 = 2d;

            stats.Add(catalogName,
            Number("Skill charges: ", n => skillChargesParameter1 * n),
            Seconds("Recharge time: ", n => rechargeTimeParameter1 * n));
        }

        private static void RegisterShieldOnly(VanillaStatRegistrar stats)
        {
            const string catalogName = "ShieldOnly";

            const double maximumHealthParameter1 = 0.25d;

            stats.Add(catalogName, Percent("Maximum health: ", n => maximumHealthParameter1 + maximumHealthParameter1 * n));
        }

        private static void RegisterLunarUtilityReplacement(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarUtilityReplacement";

            const double maximumHealthHealingParameter1 = 0.182d;
            const double skillDurationParameter1 = 3d;

            stats.Add(catalogName,
            Percent("Maximum-health healing: ", n => maximumHealthHealingParameter1 * n),
            Seconds("Skill duration: ", n => skillDurationParameter1 * n));
        }

        private static void RegisterHalfSpeedDoubleHealth(VanillaStatRegistrar stats)
        {
            const string catalogName = "HalfSpeedDoubleHealth";

            const double movementSpeedParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Maximum health: ", n => n),
            Multiplier("Movement speed: ", n => movementSpeedParameter1 / (movementSpeedParameter1 + n)));
        }

        private static void RegisterLunarBadLuck(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarBadLuck";

            const double flatSkillCooldownReductionParameter1 = 1d;

            stats.Add(catalogName,
            Seconds("Flat skill cooldown reduction: ", n => flatSkillCooldownReductionParameter1 + n),
            Number("Luck: ", n => -n));
        }

        private static void RegisterRandomDamageZone(VanillaStatRegistrar stats)
        {
            const string catalogName = "RandomDamageZone";

            const double wardRadiusParameter1 = 16d;
            const double wardRadiusParameter2 = 1.5d;
            const double wardRadiusParameter3 = 1d;

            stats.Add(catalogName, Meters("Ward radius: ", n => wardRadiusParameter1 * Math.Pow(wardRadiusParameter2, n - wardRadiusParameter3)));
        }

        private static void RegisterHalfAttackSpeedHalfCooldowns(VanillaStatRegistrar stats)
        {
            const string catalogName = "HalfAttackSpeedHalfCooldowns";

            const double cooldownReductionParameter1 = 0.5d;
            const double attackSpeedParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Cooldown reduction: ", n => VanillaFormula.Exponential(cooldownReductionParameter1, cooldownReductionParameter1, n)),
            Multiplier("Attack speed: ", n => attackSpeedParameter1 / (attackSpeedParameter1 + n)));
        }

        private static void RegisterLunarSecondaryReplacement(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarSecondaryReplacement";

            const double rootDurationParameter1 = 3d;
            const double rechargeTimeParameter1 = 5d;

            stats.Add(catalogName,
            Seconds("Root duration: ", n => rootDurationParameter1 * n),
            Seconds("Recharge time: ", n => rechargeTimeParameter1 * n));
        }

        private static void RegisterAutoCastEquipment(VanillaStatRegistrar stats)
        {
            const string catalogName = "AutoCastEquipment";

            const double cooldownReductionParameter1 = 0.5d;
            const double cooldownReductionParameter2 = 0.15d;

            stats.Add(catalogName,
            Percent("Cooldown reduction: ", n => VanillaFormula.Exponential(cooldownReductionParameter1, cooldownReductionParameter2, n)));
        }

        private static void RegisterFocusConvergence(VanillaStatRegistrar stats)
        {
            const string catalogName = "FocusConvergence";

            const double teleporterChargeTimeParameter1 = 90d;
            const double teleporterChargeTimeParameter2 = 1d;
            const double teleporterChargeTimeParameter3 = 0.3d;
            const double teleporterZoneSizeParameter1 = 1d;
            const double teleporterZoneSizeParameter2 = 2d;

            stats.Add(catalogName,
            Seconds("Teleporter charge time: ", n => teleporterChargeTimeParameter1 / (teleporterChargeTimeParameter2 + teleporterChargeTimeParameter3 * Math.Min(n, 3))),
            Multiplier("Teleporter zone size: ", n => teleporterZoneSizeParameter1 / Math.Pow(teleporterZoneSizeParameter2, Math.Min(n, 3))));
        }

        private static void RegisterRandomlyLunar(VanillaStatRegistrar stats)
        {
            const string catalogName = "RandomlyLunar";

            const double lunarItemChanceParameter1 = 0.05d;

            stats.Add(catalogName, Percent("Lunar item chance: ", n => lunarItemChanceParameter1 * n));
        }

        private static void RegisterLunarSpecialReplacement(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarSpecialReplacement";

            const double ruinDurationParameter1 = 10d;
            const double rechargeTimeParameter1 = 8d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Seconds("Ruin duration: ", n => ruinDurationParameter1 * n),
            Seconds("Recharge time: ", n => rechargeTimeParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterLunarSun(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarSun";

            const double orbCooldownParameter1 = 3d;
            const double maximumOrbsParameter1 = 2d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Seconds("Orb cooldown: ", n => orbCooldownParameter1 / n),
            Number("Maximum orbs: ", n => maximumOrbsParameter1 + n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterMonstersOnShrineUse(VanillaStatRegistrar stats)
        {
            const string catalogName = "MonstersOnShrineUse";

            const double directorCreditsParameter1 = 40d;

            stats.Add(catalogName, Number("Director credits: ", n => directorCreditsParameter1 * n));
        }

        private static void RegisterRepeatHeal(VanillaStatRegistrar stats)
        {
            const string catalogName = "RepeatHeal";

            const double maximumHealingPerSecondParameter1 = 0.1d;

            stats.Add(catalogName,
            Percent("Bonus healing: ", n => n),
            Percent("Maximum healing per second: ", n => maximumHealingPerSecondParameter1 / n));
        }

        private static void RegisterGoldOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "GoldOnHit";

            stats.Add(catalogName, Number("Gold loss multiplier: ", n => n));
        }

        private static void RegisterLunarTrinket(VanillaStatRegistrar stats)
        {
            const string catalogName = "LunarTrinket";

            stats.Add(catalogName, Number("Beads carried: ", n => n));
        }

        private static void RegisterShockDamageAura(VanillaStatRegistrar stats)
        {
            const string catalogName = "ShockDamageAura";

            const double auraCooldownParameter1 = 15d;
            const double auraCooldownParameter2 = 0.8d;
            const double auraCooldownParameter3 = 1d;

            stats.Add(catalogName, Seconds("Aura cooldown: ", n => auraCooldownParameter1 * Math.Pow(auraCooldownParameter2, n - auraCooldownParameter3)));
        }

        private static void RegisterExtraEquipment(VanillaStatRegistrar stats)
        {
            const string catalogName = "ExtraEquipment";

            stats.Add(catalogName, Number("Extra equipment slots: ", n => n));
        }

        private static void RegisterKnurl(VanillaStatRegistrar stats)
        {
            const string catalogName = "Knurl";

            const double maximumHealthParameter1 = 40d;
            const double baseRegenerationParameter1 = 1.6d;

            stats.Add(catalogName,
            Health("Maximum health: ", n => maximumHealthParameter1 * n),
            Number("Base regeneration: ", n => baseRegenerationParameter1 * n));
        }

        private static void RegisterBleedOnHitAndExplode(VanillaStatRegistrar stats)
        {
            const string catalogName = "BleedOnHitAndExplode";

            const double explosionBaseDamageParameter1 = 4d;
            const double explosionMaxHealthScalingParameter1 = 0.15d;
            const double explosionRadiusParameter1 = 16d;
            const double criticalChanceParameter1 = 0.05d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Explosion base damage: ", n => explosionBaseDamageParameter1 * n),
            Percent("Explosion max-health scaling: ", n => explosionMaxHealthScalingParameter1 * n),
            Meters("Explosion radius: ", n => explosionRadiusParameter1),
            Percent("Critical chance: ", n => criticalChanceParameter1),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterBeetleGland(VanillaStatRegistrar stats)
        {
            const string catalogName = "BeetleGland";

            stats.Add(catalogName, Number("Beetle Guards: ", n => n));
        }

        private static void RegisterParentEgg(VanillaStatRegistrar stats)
        {
            const string catalogName = "ParentEgg";

            const double healingOnHitTakenParameter1 = 15d;

            stats.Add(catalogName, Health("Healing on hit taken: ", n => healingOnHitTakenParameter1 * n));
        }

        private static void RegisterPearl(VanillaStatRegistrar stats)
        {
            const string catalogName = "Pearl";

            const double maximumHealthParameter1 = 0.1d;

            stats.Add(catalogName, Percent("Maximum health: ", n => maximumHealthParameter1 * n));
        }

        private static void RegisterFireballsOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "FireballsOnHit";

            const double procChanceAtProc10Parameter1 = 0.1d;
            const double totalDamageParameter1 = 3d;
            const double procCoefficientParameter1 = 0.7d;

            stats.Add(catalogName,
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
            Percent("Total damage: ", n => totalDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterSiphonOnLowHealth(VanillaStatRegistrar stats)
        {
            const string catalogName = "SiphonOnLowHealth";

            const double procCoefficientParameter1 = 0d;

            stats.Add(catalogName,
            Number("Maximum tethers: ", n => n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterSprintWisp(VanillaStatRegistrar stats)
        {
            const string catalogName = "SprintWisp";

            const double wispDamageParameter1 = 3d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Wisp damage: ", n => wispDamageParameter1 * n),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterShinyPearl(VanillaStatRegistrar stats)
        {
            const string catalogName = "ShinyPearl";

            const double allStatsParameter1 = 0.1d;

            stats.Add(catalogName, Percent("All stats: ", n => allStatsParameter1 * n));
        }

        private static void RegisterTitanGoldDuringTP(VanillaStatRegistrar stats)
        {
            const string catalogName = "TitanGoldDuringTP";

            const double aurelioniteDamageParameter1 = 0.5d;

            stats.Add(catalogName,
            Multiplier("Aurelionite damage: ", n => Math.Pow(n, aurelioniteDamageParameter1)),
            Multiplier("Aurelionite health: ", n => n));
        }

        private static void RegisterNovaOnLowHealth(VanillaStatRegistrar stats)
        {
            const string catalogName = "NovaOnLowHealth";

            const double rechargeTimeParameter1 = 30d;
            const double rechargeTimeParameter2 = 1d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Seconds("Recharge time: ", n => rechargeTimeParameter1 / (rechargeTimeParameter2 + n)),
            Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterRoboBallBuddy(VanillaStatRegistrar stats)
        {
            const string catalogName = "RoboBallBuddy";

            stats.Add(catalogName, Percent("Core damage per ally: ", n => n));
        }

        private static void RegisterMinorConstructOnKill(VanillaStatRegistrar stats)
        {
            const string catalogName = "MinorConstructOnKill";

            const double maximumConstructsParameter1 = 4d;

            stats.Add(catalogName, Number("Maximum constructs: ", n => maximumConstructsParameter1 * n));
        }

        private static void RegisterLightningStrikeOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "LightningStrikeOnHit";

            const double procChanceAtProc10Parameter1 = 0.1d;
            const double lightningDamageParameter1 = 5d;
            const double procCoefficientParameter1 = 1d;

            stats.Add(catalogName,
            Percent("Proc chance at proc 1.0: ", n => procChanceAtProc10Parameter1),
                Percent("Lightning damage: ", n => lightningDamageParameter1 * n),
                Proc("Proc coefficient: ", procCoefficientParameter1));
        }

        private static void RegisterPowerPyramid(VanillaStatRegistrar stats)
        {
            const string catalogName = "PowerPyramid";
            const double movementSpeed = 0.15d;

            stats.Add(catalogName, Percent("Movement speed: ", stacks => movementSpeed));
        }

        private static void RegisterPowerCube(VanillaStatRegistrar stats)
        {
            const string catalogName = "PowerCube";
            const double baseArmorIncrease = 0.5d;

            stats.Add(catalogName, Percent("Base armor increase: ", stacks => baseArmorIncrease));
        }

        private static void RegisterPowerOrbSphere(VanillaStatRegistrar stats)
        {
            const string catalogName = "PowerOrbSphere";
            const double attackSpeed = 0.15d;

            stats.Add(catalogName, Percent("Attack speed: ", stacks => attackSpeed));
        }

        private static void RegisterOnLevelUpFreeUnlock(VanillaStatRegistrar stats)
        {
            const string catalogName = "OnLevelUpFreeUnlock";
            const double maximumFreeUnlocks = 3d;
            const double goldPriceIncreasePerStack = 0.5d;

            stats.Add(
                catalogName,
                Number("Free unlocks per level: ", stacks => Math.Min(stacks, maximumFreeUnlocks)),
                Percent("Gold price increase: ", stacks => goldPriceIncreasePerStack * stacks));
        }

        private static void RegisterTransferDebuffOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "TransferDebuffOnHit";
            const double firstStackMultiplier = 0.7d;
            const double multiplierPerExtraStack = 0.9d;
            const double baseline = -1d;
            const double baseArmorPenalty = -20d;
            const double armorPenaltyPerStack = -15d;

            stats.Add(
                catalogName,
                Percent("Damage multiplier: ", stacks => baseline + firstStackMultiplier * Math.Pow(multiplierPerExtraStack, stacks - 1)),
                Percent("Attack speed multiplier: ", stacks => baseline + firstStackMultiplier * Math.Pow(multiplierPerExtraStack, stacks - 1)),
                Percent("Movement speed multiplier: ", stacks => baseline + firstStackMultiplier * Math.Pow(multiplierPerExtraStack, stacks - 1)),
                Number("Armor: ", stacks => baseArmorPenalty + armorPenaltyPerStack * stacks));
        }

        private static void RegisterWyrmOnHit(VanillaStatRegistrar stats)
        {
            const string catalogName = "WyrmOnHit";
            const double baseProcChance = 0.1d;
            const double damagePerStack = 5d;
            const double procCoefficient = 0.5d;

            stats.Add(
                catalogName,
                Percent("Base proc chance at proc 1.0: ", stacks => baseProcChance),
                Percent("Damage per second: ", stacks => damagePerStack * stacks),
                Proc("Proc coefficient: ", procCoefficient));
        }

        private static void RegisterScrapWhite(VanillaStatRegistrar stats)
        {
            const string catalogName = "ScrapWhite";
            const double movementSpeedPerStack = 0.06d;

            stats.Add(catalogName, Percent("Drifter movement speed: ", stacks => movementSpeedPerStack * stacks));
        }

        private static void RegisterScrapGreen(VanillaStatRegistrar stats)
        {
            const string catalogName = "ScrapGreen";
            const double baseRegenerationPerStack = 3d;

            stats.Add(catalogName, Number("Drifter base regeneration: ", stacks => baseRegenerationPerStack * stacks));
        }

        private static void RegisterRegeneratingScrap(VanillaStatRegistrar stats)
        {
            const string catalogName = "RegeneratingScrap";
            const double baseRegenerationPerStack = 3d;

            stats.Add(catalogName, Number("Drifter base regeneration: ", stacks => baseRegenerationPerStack * stacks));
        }

        private static void RegisterScrapRed(VanillaStatRegistrar stats)
        {
            const string catalogName = "ScrapRed";
            const double attackSpeedPerStack = 0.3d;

            stats.Add(catalogName, Percent("Drifter attack speed: ", stacks => attackSpeedPerStack * stacks));
        }

        private static void RegisterScrapYellow(VanillaStatRegistrar stats)
        {
            const string catalogName = "ScrapYellow";
            const double baseCooldownReduction = 0.25d;
            const double cooldownReductionPerStack = 0.25d;

            stats.Add(
                catalogName,
                Percent(
                    "Drifter cooldown reduction: ",
                    stacks => VanillaFormula.Exponential(
                        baseCooldownReduction,
                        cooldownReductionPerStack,
                        stacks)));
        }
    }
}
