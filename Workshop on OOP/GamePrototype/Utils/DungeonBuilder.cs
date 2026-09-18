using GamePrototype.Dungeon;

namespace GamePrototype.Utils
{
    /// <summary>
    /// Задание 3: абстрактный строитель подземелья.
    /// Раньше это был статический класс, теперь у него две реализации.
    /// </summary>
    public abstract class DungeonBuilder
    {
        protected readonly UnitFactory UnitFactory;

        protected DungeonBuilder(UnitFactory unitFactory) => UnitFactory = unitFactory;

        /// <summary>
        /// Возвращает первую комнату подземелья.
        /// </summary>
        public abstract DungeonRoom BuildDungeon();
    }
}
