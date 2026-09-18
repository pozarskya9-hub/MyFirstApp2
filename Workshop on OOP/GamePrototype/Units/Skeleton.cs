namespace GamePrototype.Units
{
    // Задание 3: отдельный вид врага для сложного уровня.
    public sealed class Skeleton : Unit
    {
        public Skeleton(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {
        }

        public override uint GetUnitDamage() => BaseDamage;

        public override void HandleCombatComplete() => Health = MaxHealth;

        // Скелет получает меньше урона: кости плохо режутся.
        protected override uint CalculateAppliedDamage(uint damage) => damage == 0 ? 0 : damage - damage / 4;
    }
}
