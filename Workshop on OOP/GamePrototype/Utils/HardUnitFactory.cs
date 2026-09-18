using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    /// <summary>
    /// Задание 3: сложный уровень - слабый герой без брони, опасные враги.
    /// </summary>
    public sealed class HardUnitFactory : UnitFactory
    {
        public override Player CreatePlayer(string? name)
        {
            var player = new Player(GetPlayerName(name), 24, 24, 4);
            player.EquipSilently(new Weapon(6, 6, "Rusty Sword"));
            player.AddItemToInventory(new Grindstone(GameConstants.Grindstone));
            return player;
        }

        public override Unit CreateEnemy()
        {
            var skeleton = new Skeleton(GameConstants.Skeleton, 26, 26, 5);
            skeleton.AddItemToInventory(new Grindstone(GameConstants.Grindstone));
            return skeleton;
        }

        public override Unit CreateBoss()
        {
            var skeletonKing = new Skeleton($"{GameConstants.Skeleton} King", 40, 40, 8);
            skeletonKing.AddItemToInventory(new Gold());
            return skeletonKing;
        }
    }
}
