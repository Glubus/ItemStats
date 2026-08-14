using RoR2;

namespace ItemStats.Stats
{
    public sealed class EquipmentStatContext
    {
        public EquipmentStatContext(EquipmentDef equipment, CharacterMaster characterMaster = null)
        {
            Equipment = equipment;
            CharacterMaster = characterMaster;
        }

        public EquipmentDef Equipment { get; }
        public CharacterMaster CharacterMaster { get; }
        public Inventory Inventory => CharacterMaster == null ? null : CharacterMaster.inventory;
    }
}
