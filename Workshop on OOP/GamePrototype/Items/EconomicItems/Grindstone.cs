using GamePrototype.Utils;

namespace GamePrototype.Items.EconomicItems
{
    public sealed class Grindstone : EconomicItem
    {
        // Задание 1: сколько прочности возвращает камень.
        public uint RepairValue => GameConstants.GRINDSTONE_REPAIR;

        public override bool Stackable => false;

        public Grindstone(string name) : base(name)
        {
        }
    }
}
