using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    // Задание 2: класс больше не sealed, чтобы от него можно было
    // унаследовать оружие дальнего боя.
    public class Weapon : EquipItem
    {
        public Weapon(uint damage, uint durability, string name) : base(durability, name) => Damage = damage;

        public uint Damage { get; }

        public override EquipSlot Slot => EquipSlot.Weapon;

        public override string ToString() => $"{Name} [damage {Damage}, durability {Durability}/{MaxDurability}]";
    }
}
