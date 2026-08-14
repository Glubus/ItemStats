using RoR2;

namespace ItemStats.Stats
{
    public sealed class ItemStatContext
    {
        public ItemStatContext(ItemDef item, int stackCount, CharacterMaster characterMaster = null)
        {
            Item = item;
            StackCount = stackCount < 1 ? 1 : stackCount;
            CharacterMaster = characterMaster;
        }

        public ItemDef Item { get; }
        public int StackCount { get; }
        public CharacterMaster CharacterMaster { get; }
        public Inventory Inventory => CharacterMaster == null ? null : CharacterMaster.inventory;
    }
}
