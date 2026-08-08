namespace RPG
{
    public class Weapon
    {
        public string Name { get; }
        public Interval Damage { get; }
        public float Durability { get; } = 1f;

        public Weapon(string name)
        {
            Name = name;
            Damage = new Interval(1, 10);
        }

        public Weapon(string name, int minDamage, int maxDamage)
        {
            Name = name;
            Damage = new Interval(minDamage, maxDamage);
        }

        public int GetDamage()
        {
            return (int)Damage.Get();
        }

        public override string ToString()
        {
            return $"{Name} (Damage: {Damage.Min}-{Damage.Max})";
        }
    }

}
