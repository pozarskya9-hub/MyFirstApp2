using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Utils
{
    public sealed class EasyDungeonBuilder : DungeonBuilder
    {
        public EasyDungeonBuilder(UnitFactory unitFactory) : base(unitFactory)
        {
        }

        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", UnitFactory.CreateEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var goldRoom = new DungeonRoom("Gold", new Gold());
            var helmetRoom = new DungeonRoom("Helmet", new Helmet(10, 10, "Iron Helmet"));
            var stoneRoom = new DungeonRoom("Grindstone", new Grindstone(GameConstants.Grindstone));
            var bowRoom = new DungeonRoom("Bow", new RangeWeapon(8, 10, 5, "Short Bow"));
            var bossRoom = new DungeonRoom("Boss", UnitFactory.CreateBoss());
            var swordRoom = new DungeonRoom("Treasure", new Weapon(14, 12, "Hero Sword"));
            var finalRoom = new DungeonRoom("Final");

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, goldRoom);
            monsterRoom.TrySetDirection(Direction.Left, helmetRoom);

            emptyRoom.TrySetDirection(Direction.Forward, stoneRoom);

            goldRoom.TrySetDirection(Direction.Forward, bowRoom);
            helmetRoom.TrySetDirection(Direction.Forward, bowRoom);
            stoneRoom.TrySetDirection(Direction.Forward, bowRoom);

            bowRoom.TrySetDirection(Direction.Forward, bossRoom);
            bossRoom.TrySetDirection(Direction.Forward, swordRoom);
            swordRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
