namespace GamePrototype.Utils
{
    public static class GameConstants
    {
        public static string Gold = "Gold";
        public static string HealthPotion = "Health Potion";
        public static string Grindstone = nameof(Grindstone);
        public static string Goblin = nameof(Goblin);
        public static string Skeleton = nameof(Skeleton);

        // Задание 1: за каждое получение урона броня теряет один пункт прочности.
        public const uint ARMOUR_DURABILITY_LOSS = 1;
        public const uint WEAPON_DURABILITY_LOSS = 1;
        public const uint GRINDSTONE_REPAIR = 5;
    }
}
