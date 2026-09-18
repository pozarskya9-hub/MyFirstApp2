using GamePrototype.Units;

namespace GamePrototype.Utils
{
    /// <summary>
    /// Задание 3: абстрактная фабрика юнитов.
    /// Наследники создают разных персонажей и врагов в зависимости от сложности.
    /// </summary>
    public abstract class UnitFactory
    {
        public abstract Player CreatePlayer(string? name);

        public abstract Unit CreateEnemy();

        public abstract Unit CreateBoss();

        protected string GetPlayerName(string? name) => string.IsNullOrWhiteSpace(name) ? "Player" : name;
    }
}
