using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    // Задание 2: класс больше не sealed, чтобы от него можно было унаследовать шлем.
    public class Armour : EquipItem
    {
        public Armour(uint defence, uint durability, string name) : base(durability, name) => Defence = defence;

        public uint Defence { get; }

        public override EquipSlot Slot => EquipSlot.Armour;

        public override string ToString() => $"{Name} [defence {Defence}%, durability {Durability}/{MaxDurability}]";
    }
}
