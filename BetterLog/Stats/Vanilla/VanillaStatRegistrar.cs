using System;
using BepInEx.Logging;
using BetterLog.Mechanics;
using RoR2;

namespace BetterLog.Stats
{
    internal sealed class VanillaStatRegistrar
    {
        private readonly StatRegistry registry;
        private readonly MechanicCatalog mechanicCatalog;
        private readonly ManualLogSource logger;
        private int registeredCount;

        public VanillaStatRegistrar(
            StatRegistry registry,
            MechanicCatalog mechanicCatalog,
            ManualLogSource logger)
        {
            this.registry = registry ?? throw new ArgumentNullException(nameof(registry));
            this.mechanicCatalog = mechanicCatalog ??
                                   throw new ArgumentNullException(nameof(mechanicCatalog));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void RegisterAll()
        {
            VanillaCommonStats.Register(this);
            VanillaUncommonStats.Register(this);
            VanillaLegendaryStats.Register(this);
            VanillaBossLunarVoidStats.Register(this);
            logger.LogInfo("Registered explicit vanilla stats for " + registeredCount + " items.");
        }

        public void Add(string catalogName, params VanillaStatLine[] lines)
        {
            ItemIndex itemIndex = ItemCatalog.FindItemIndex(catalogName);
            if (itemIndex == ItemIndex.None)
            {
                return;
            }

            VanillaStatDefinition definition = new VanillaStatDefinition(lines);
            if (registry.TryRegister(itemIndex, definition.Render))
            {
                System.Collections.Generic.List<MechanicLine> mechanics =
                    new System.Collections.Generic.List<MechanicLine>();
                foreach (VanillaStatLine line in lines)
                {
                    MechanicLine mechanic = line.ToMechanicLine();
                    if (mechanic != null)
                    {
                        mechanics.Add(mechanic);
                    }
                }

                if (mechanics.Count > 0)
                {
                    mechanicCatalog.Register(
                        itemIndex,
                        new MechanicDefinition(catalogName, mechanics));
                }

                registeredCount++;
            }
        }

        public static VanillaStatLine Number(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Number);
        }

        public static VanillaStatLine Percent(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Percentage);
        }

        public static VanillaStatLine Seconds(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Seconds);
        }

        public static VanillaStatLine Meters(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Meters);
        }

        public static VanillaStatLine Health(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Health);
        }

        public static VanillaStatLine Multiplier(string label, Func<int, double> formula)
        {
            return Line(label, formula, VanillaStatUnit.Multiplier);
        }

        public static VanillaStatLine Proc(string label, double value)
        {
            return Line(label, stacks => value, VanillaStatUnit.ProcCoefficient);
        }

        public static VanillaStatLine ContextNumber(
            string label,
            Func<ItemStatContext, double> formula)
        {
            return new VanillaStatLine(label, formula, VanillaStatUnit.Number);
        }

        public static VanillaStatLine ContextPercent(
            string label,
            Func<ItemStatContext, double> formula)
        {
            return new VanillaStatLine(label, formula, VanillaStatUnit.Percentage);
        }

        private static VanillaStatLine Line(
            string label,
            Func<int, double> formula,
            VanillaStatUnit unit)
        {
            return new VanillaStatLine(
                label,
                context => formula(context.StackCount),
                unit,
                formula);
        }
    }
}
