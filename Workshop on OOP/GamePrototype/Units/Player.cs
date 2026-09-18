using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {
        }

        #region Задание 2: атака основным или дальним оружием

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon && !weapon.IsBroken)
            {
                weapon.ReduceDurability(GameConstants.WEAPON_DURABILITY_LOSS);
                ReportIfBroken(weapon);
                return BaseDamage + weapon.Damage;
            }

            // Основного оружия нет или оно сломано - стреляем из оружия дальнего боя.
            if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem)
                && rangeItem is RangeWeapon rangeWeapon
                && !rangeWeapon.IsBroken
                && rangeWeapon.TryShoot())
            {
                Console.WriteLine($"{Name} has no melee weapon and shoots from {rangeWeapon.Name}. Ammo left: {rangeWeapon.Ammo}");
                rangeWeapon.ReduceDurability(GameConstants.WEAPON_DURABILITY_LOSS);
                ReportIfBroken(rangeWeapon);
                return BaseDamage + rangeWeapon.Damage;
            }

            Console.WriteLine($"{Name} attacks with bare hands");
            return BaseDamage;
        }

        #endregion

        #region Задание 2: добавление и замена экипировки

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                EquipOrReplace(equipItem);
                return;
            }

            base.AddItemToInventory(item);
        }

        /// <summary>
        /// Если слот свободен - предмет надевается.
        /// Если слот занят - игрок вводит Yes, чтобы заменить экипировку.
        /// </summary>
        public void EquipOrReplace(EquipItem equipItem)
        {
            if (!_equipment.ContainsKey(equipItem.Slot))
            {
                _equipment.Add(equipItem.Slot, equipItem);
                Console.WriteLine($"{Name} equips {equipItem} to slot [{equipItem.Slot}]");
                return;
            }

            var currentItem = _equipment[equipItem.Slot];
            Console.WriteLine($"Slot [{equipItem.Slot}] is already used by {currentItem}");
            Console.WriteLine($"New item found: {equipItem}");
            Console.WriteLine("Replace equipment? Type Yes to replace, anything else to keep current");

            var answer = Console.ReadLine();
            if (answer != null && answer.Trim().ToLower() == "yes")
            {
                _equipment[equipItem.Slot] = equipItem;
                Console.WriteLine($"Equipment replaced: {currentItem.Name} -> {equipItem.Name}");
                base.AddItemToInventory(currentItem);
            }
            else
            {
                Console.WriteLine($"{currentItem.Name} stays equipped");
                base.AddItemToInventory(equipItem);
            }
        }

        /// <summary>
        /// Экипировать без вопросов - нужно фабрике при создании персонажа.
        /// </summary>
        public void EquipSilently(EquipItem equipItem) => _equipment[equipItem.Slot] = equipItem;

        #endregion

        #region Задание 1: прочность брони, зелья и точильный камень

        // Метод вызывается из Unit.ApplyDamage при каждом получении урона.
        protected override void DamageReceiveHandler()
        {
            ReduceArmourDurability(EquipSlot.Armour);
            ReduceArmourDurability(EquipSlot.Helmet);
        }

        private void ReduceArmourDurability(EquipSlot slot)
        {
            if (!_equipment.TryGetValue(slot, out var item) || item.IsBroken)
            {
                return;
            }

            item.ReduceDurability(GameConstants.ARMOUR_DURABILITY_LOSS);
            Console.WriteLine($"{item.Name} durability: {item.Durability}/{item.MaxDurability}");
            ReportIfBroken(item);
        }

        private void ReportIfBroken(EquipItem item)
        {
            if (item.IsBroken)
            {
                Console.WriteLine($"{item.Name} is broken and does not work until repaired!");
            }
        }

        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            // Идём с конца, потому что использованные предметы удаляются из списка.
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i] is EconomicItem economicItem && TryUseEconomicItem(economicItem))
                {
                    Inventory.TryRemove(economicItem);
                }
            }
        }

        private bool TryUseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion)
            {
                if (Health >= MaxHealth)
                {
                    return false;
                }

                Health = Health + healthPotion.HealthRestore > MaxHealth
                    ? MaxHealth
                    : Health + healthPotion.HealthRestore;
                Console.WriteLine($"{Name} uses {healthPotion.Name}. Health: {Health}/{MaxHealth}");
                return true;
            }

            if (economicItem is Grindstone grindstone)
            {
                var itemToRepair = GetItemToRepair();
                if (itemToRepair == null)
                {
                    return false;
                }

                itemToRepair.Repair(grindstone.RepairValue);
                Console.WriteLine($"{Name} uses {grindstone.Name} on {itemToRepair.Name}. Durability: {itemToRepair.Durability}/{itemToRepair.MaxDurability}");
                // true = предмет использован, значит он пропадёт из инвентаря.
                return true;
            }

            return false;
        }

        /// <summary>
        /// Точим сначала оружие, потом броню - то, что повреждено.
        /// </summary>
        private EquipItem? GetItemToRepair()
        {
            var order = new[] { EquipSlot.Weapon, EquipSlot.RangeWeapon, EquipSlot.Armour, EquipSlot.Helmet };
            for (int i = 0; i < order.Length; i++)
            {
                if (_equipment.TryGetValue(order[i], out var item) && item.Durability < item.MaxDurability)
                {
                    return item;
                }
            }

            return null;
        }

        #endregion

        protected override uint CalculateAppliedDamage(uint damage)
        {
            uint defence = 0;

            if (_equipment.TryGetValue(EquipSlot.Armour, out var armourItem) && armourItem is Armour armour && !armour.IsBroken)
            {
                defence += armour.Defence;
            }

            if (_equipment.TryGetValue(EquipSlot.Helmet, out var helmetItem) && helmetItem is Helmet helmet && !helmet.IsBroken)
            {
                defence += helmet.Defence;
            }

            if (defence > 90)
            {
                defence = 90;
            }

            return damage - (uint)(damage * (defence / 100f));
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Equipment:");
            var slots = new[] { EquipSlot.Weapon, EquipSlot.RangeWeapon, EquipSlot.Armour, EquipSlot.Helmet };
            for (int i = 0; i < slots.Length; i++)
            {
                var value = _equipment.TryGetValue(slots[i], out var item) ? item.ToString() : "empty";
                builder.AppendLine($"[{slots[i]}] : {value}");
            }
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++)
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }
    }
}
