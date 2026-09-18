using GamePrototype.Items.EconomicItems;
using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public abstract class EquipItem : Item
    {
        private uint _durability;
        private readonly uint _maxDurability;

        public uint Durability { get => _durability; protected set => _durability = value; }

        public uint MaxDurability => _maxDurability;

        // Задание 1: сломанная экипировка перестаёт работать, пока её не починят.
        public bool IsBroken => _durability == 0;

        public override bool Stackable => false;

        public abstract EquipSlot Slot { get; }

        protected EquipItem(uint maxDurability, string name) : base(name)
        {
            _maxDurability = maxDurability;
            _durability = maxDurability;
        }

        // Задание 1: уменьшение прочности. uint не может быть меньше нуля,
        // поэтому обязательно проверяем, иначе будет переполнение.
        public void ReduceDurability(uint delta) =>
            _durability = delta > _durability ? 0 : _durability - delta;

        // Задание 1: ремонт. Работает так же, как восстановление здоровья у юнита:
        // прибавляем, но не выше максимума.
        public void Repair(uint delta) =>
            _durability = _durability + delta > _maxDurability
            ? _maxDurability
            : _durability + delta;

        public override string ToString() => $"{Name} [{Durability}/{MaxDurability}]";
    }
}
