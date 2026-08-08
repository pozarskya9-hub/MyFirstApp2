namespace RPG
{
    public class Unit
    {
        private float _health;

        public string Name { get; }
        public float Health => _health;

        public Interval Damage { get; }   // заменили фиксированный урон на интервал
        public float Armor { get; } = 0.6f;

        public Unit() : this("Unknown Unit", 0, 10) { }

        public Unit(string name) : this(name, 0, 10) { }

        public Unit(string name, int minDamage, int maxDamage)
        {
            Name = name;
            _health = 100f;
            Damage = new Interval(minDamage, maxDamage);
        }

        public float GetRealHealth()
        {
            return _health * (1f + Armor);
        }

        public bool SetDamage(float value)
        {
            _health -= value * Armor;
            return _health <= 0f;
        }

        public override string ToString()
        {
            return $"{Name} (HP: {Health}, Damage: {Damage.Min}-{Damage.Max})";
        }
    }
}
