using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    // Задание 2: новый вид оружия. Наследуется от Weapon и занимает отдельный слот.
    public sealed class RangeWeapon : Weapon
    {
        public RangeWeapon(uint damage, uint durability, uint ammo, string name) : base(damage, durability, name) => Ammo = ammo;

        public uint Ammo { get; private set; }

        public override EquipSlot Slot => EquipSlot.RangeWeapon;

        public bool TryShoot()
        {
            if (Ammo == 0)
            {
                return false;
            }

            Ammo--;
            return true;
        }

        public override string ToString() => $"{Name} [damage {Damage}, ammo {Ammo}, durability {Durability}/{MaxDurability}]";
    }
}
