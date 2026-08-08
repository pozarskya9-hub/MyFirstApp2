namespace RPG
{
    public struct Room
    {
        public Unit Unit;
        public Weapon Weapon;

        public Room(Unit unit, Weapon weapon)
        {
            Unit = unit;
            Weapon = weapon;
        }

        public override string ToString()
        {
            return $"Unit: {Unit}\nWeapon: {Weapon}";
        }
    }

}
