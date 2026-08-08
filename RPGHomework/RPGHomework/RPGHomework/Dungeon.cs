namespace RPG
{
public class Dungeon
{
    private Room[] rooms;

    public Dungeon()
    {
        rooms = new Room[]
        {
            new Room(new Unit("Alex", 0, 15), new Weapon("Sword", 5, 12)),
            new Room(new Unit("Goblin", 1, 5), new Weapon("Dagger", 2, 4)),
            new Room(new Unit("Orc", 3, 10), new Weapon("Axe", 4, 9))
        };
    }

    public void ShowRooms()
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            var room = rooms[i];
            Console.WriteLine($"Room {i + 1}:");
            Console.WriteLine("Unit of room: " + room.Unit);
            Console.WriteLine("Weapon of room: " + room.Weapon);
            Console.WriteLine("—");
        }
    }
}
}
