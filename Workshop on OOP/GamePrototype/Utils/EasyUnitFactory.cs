using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    /// <summary>
    /// Задание 3: лёгкий уровень - крепкий герой, слабые враги, есть расходники.
    /// </summary>
    public sealed class EasyUnitFactory : UnitFactory
    {
        public override Player CreatePlayer(string? name)
        {
            var player = new Player(GetPlayerName(name), 40, 40, 6);
            player.EquipSilently(new Weapon(10, 15, "Sword"));
            player.EquipSilently(new Armour(20, 15, "Armour"));
            player.AddItemToInventory(new HealthPotion(GameConstants.HealthPotion));
            player.AddItemToInventory(new Grindstone(GameConstants.Grindstone));
            return player;
        }

        public override Unit CreateEnemy()
        {
            var goblin = new Goblin(GameConstants.Goblin, 18, 18, 2);
            goblin.AddItemToInventory(new Gold());
            return goblin;
        }

        public override Unit CreateBoss()
        {
            var goblinChief = new Goblin($"{GameConstants.Goblin} Chief", 26, 26, 4);
            goblinChief.AddItemToInventory(new HealthPotion(GameConstants.HealthPotion));
            return goblinChief;
        }
    }
}
