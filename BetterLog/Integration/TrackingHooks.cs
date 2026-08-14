using System;
using BepInEx.Logging;
using BetterLog.Persistence;
using BetterLog.Tracking;
using RoR2;

namespace BetterLog.Integration
{
    internal sealed class TrackingHooks : IHookGroup
    {
        private readonly IBetterLogRepository repository;
        private readonly ManualLogSource logger;
        private readonly RunTracker tracker = new RunTracker();
        private bool installed;
        private bool runActive;

        public TrackingHooks(IBetterLogRepository repository, ManualLogSource logger)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

            Run.onRunStartGlobal += OnRunStart;
            Run.onRunDestroyGlobal += OnRunDestroy;
            Run.onClientGameOverGlobal += OnClientGameOver;
            Stage.onStageStartGlobal += OnStageStart;
            Inventory.onInventoryChangedGlobal += OnInventoryChanged;
            GlobalEventManager.onCharacterDeathGlobal += OnCharacterDeath;
            On.RoR2.EquipmentSlot.OnEquipmentExecuted_byte_byte_EquipmentIndex +=
                OnEquipmentExecuted;
            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            Run.onRunStartGlobal -= OnRunStart;
            Run.onRunDestroyGlobal -= OnRunDestroy;
            Run.onClientGameOverGlobal -= OnClientGameOver;
            Stage.onStageStartGlobal -= OnStageStart;
            Inventory.onInventoryChangedGlobal -= OnInventoryChanged;
            GlobalEventManager.onCharacterDeathGlobal -= OnCharacterDeath;
            On.RoR2.EquipmentSlot.OnEquipmentExecuted_byte_byte_EquipmentIndex -=
                OnEquipmentExecuted;
            TryFlush("plugin shutdown");
            runActive = false;
            installed = false;
        }

        private void OnRunStart(Run run)
        {
            TryBeginRun();
        }

        private bool TryBeginRun()
        {
            if (runActive)
            {
                return true;
            }

            if (Run.instance == null)
            {
                return false;
            }

            if (!RoR2TrackingContext.TryGetLocalPlayer(
                    out LocalUser localUser,
                    out CharacterMaster master))
            {
                return false;
            }

            tracker.BeginRun(
                RoR2TrackingContext.GetProfileKey(localUser.userProfile),
                localUser.userProfile.name,
                Guid.NewGuid(),
                RoR2TrackingContext.GetSurvivorName(master),
                DateTime.UtcNow);
            tracker.ObserveInventory(RoR2TrackingContext.CaptureInventory(master.inventory));
            runActive = true;
            return true;
        }

        private void OnRunDestroy(Run run)
        {
            TryFlush("run teardown");
            runActive = false;
        }

        private void OnStageStart(Stage stage)
        {
            TryBeginRun();
            TryFlush("stage start");
        }

        private void OnClientGameOver(Run run, RunReport report)
        {
            if (!runActive || report == null || report.gameEnding == null)
            {
                return;
            }

            tracker.CompleteRun(report.gameEnding.isWin, DateTime.UtcNow);
            TryFlush("game over");
        }

        private void OnInventoryChanged(Inventory inventory)
        {
            if (!TryBeginRun() ||
                !RoR2TrackingContext.TryGetLocalPlayer(out _, out CharacterMaster master) ||
                master.inventory != inventory)
            {
                return;
            }

            tracker.ObserveInventory(RoR2TrackingContext.CaptureInventory(inventory));
        }

        private void OnCharacterDeath(DamageReport report)
        {
            if (!TryBeginRun() || report == null ||
                !RoR2TrackingContext.TryGetLocalPlayer(out _, out CharacterMaster master) ||
                report.attackerMaster != master)
            {
                return;
            }

            tracker.RecordKill();
        }

        private void OnEquipmentExecuted(
            On.RoR2.EquipmentSlot.orig_OnEquipmentExecuted_byte_byte_EquipmentIndex orig,
            EquipmentSlot self,
            byte slot,
            byte set,
            EquipmentIndex index)
        {
            orig(self, slot, set, index);
            if (!TryBeginRun() || self == null || self.characterBody == null ||
                !RoR2TrackingContext.TryGetLocalPlayer(out _, out CharacterMaster master) ||
                self.characterBody.master != master)
            {
                return;
            }

            EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(index);
            if (equipment != null)
            {
                tracker.RecordEquipmentActivation(equipment.name);
            }
        }

        private void TryFlush(string reason)
        {
            if (!runActive)
            {
                return;
            }

            try
            {
                RunCheckpoint checkpoint = tracker.CreateCheckpoint();
                repository.ApplyCheckpoint(checkpoint);
                tracker.AcknowledgeCheckpoint(checkpoint.Sequence);
            }
            catch (Exception exception)
            {
                logger.LogError("BetterLog could not save the " + reason +
                                " checkpoint: " + exception);
            }
        }
    }
}
