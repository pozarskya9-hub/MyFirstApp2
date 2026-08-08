namespace RPG
{
    public class Unit
    {
        // ---------- ПОЛЯ ----------
        private float _health; // приватное поле для здоровья

        // ---------- СВОЙСТВА ----------

        // 1. Имя юнита — задаётся в конструкторе, только для чтения
        public string Name { get; }

        // 2. Здоровье — приватное поле, только для чтения
        public float Health => _health;

        // 3. Урон — только для чтения, всегда равен 5
        public int Damage { get; } = 5;

        // 4. Броня — только для чтения, всегда равна 0.6f
        public float Armor { get; } = 0.6f;


        // ---------- КОНСТРУКТОРЫ ----------

        // 1. Конструктор без аргументов → вызывает конструктор с аргументом
        public Unit() : this("Unknown Unit")
        {
        }

        // 2. Конструктор со строковым аргументом
        public Unit(string name)
        {
            Name = name;
            _health = 100f; // можно задать любое стартовое здоровье, ТЗ не ограничивает
        }


        // ---------- МЕТОДЫ ----------

        // 1. Фактическое здоровье: Health * (1 + Armor)
        public float GetRealHealth()
        {
            return _health * (1f + Armor);
        }

        // 2. Получить урон
        public bool SetDamage(float value)
        {
            _health -= value * Armor;

            // true — юнит погиб
            return _health <= 0f;
        }
    }
}
