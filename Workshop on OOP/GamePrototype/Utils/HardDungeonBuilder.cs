using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Utils
{
    public sealed class HardDungeonBuilder : DungeonBuilder
    {
        public HardDungeonBuilder(UnitFactory unitFactory) : base(unitFactory)
        {
        }

        public override DungeonRoom BuildDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var firstEnemyRoom = new DungeonRoom("Crypt", UnitFactory.CreateEnemy());
            var secondEnemyRoom = new DungeonRoom("Catacombs", UnitFactory.CreateEnemy());
            var crossbowRoom = new DungeonRoom("Armoury", new RangeWeapon(9, 6, 3, "Cracked Crossbow"));
            var helmetRoom = new DungeonRoom("Helmet", new Helmet(5, 5, "Dented Helmet"));
            var armourRoom = new DungeonRoom("Armour", new Armour(12, 8, "Patched Armour"));
            var thirdEnemyRoom = new DungeonRoom("Tomb", UnitFactory.CreateEnemy());
            var bossRoom = new DungeonRoom("Throne", UnitFactory.CreateBoss());
            var finalRoom = new DungeonRoom("Final");

            enter.TrySetDirection(Direction.Right, firstEnemyRoom);
            enter.TrySetDirection(Direction.Left, secondEnemyRoom);

            firstEnemyRoom.TrySetDirection(Direction.Forward, crossbowRoom);
            firstEnemyRoom.TrySetDirection(Direction.Right, helmetRoom);

            secondEnemyRoom.TrySetDirection(Direction.Forward, armourRoom);

            crossbowRoom.TrySetDirection(Direction.Forward, thirdEnemyRoom);
            helmetRoom.TrySetDirection(Direction.Forward, thirdEnemyRoom);
            armourRoom.TrySetDirection(Direction.Forward, thirdEnemyRoom);

            thirdEnemyRoom.TrySetDirection(Direction.Forward, bossRoom);
            bossRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
