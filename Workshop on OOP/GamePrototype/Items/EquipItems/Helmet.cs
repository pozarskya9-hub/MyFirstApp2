using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    // Задание 2: новый вид брони. Наследуется от Armour и занимает отдельный слот.
    public sealed class Helmet : Armour
    {
        public Helmet(uint defence, uint durability, string name) : base(defence, durability, name)
        {
        }

        public override EquipSlot Slot => EquipSlot.Helmet;
    }
}
