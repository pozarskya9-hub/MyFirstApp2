Homework: RPG Class — Unit
Этот проект содержит реализацию класса Unit для RPG‑игры.
По заданию необходимо было выбрать один из двух классов (Unit или Weapon) и реализовать его строго по техническому заданию.
В данной работе реализован класс Unit.

Описание класса Unit
Класс Unit моделирует игрового персонажа и включает:

Свойства
Name — имя юнита

задаётся в конструкторе

доступно только для чтения

Health — здоровье

приватное поле float

доступно только для чтения

Damage — урон

тип int

фиксированное значение: 5

Armor — броня

тип float

фиксированное значение: 0.6f

Конструкторы
Unit()

без аргументов

вызывает конструктор с аргументом через this

имя по умолчанию: "Unknown Unit"

Unit(string name)

задаёт имя юнита

устанавливает базовое здоровье

Методы
GetRealHealth()

возвращает фактическое здоровье

формула: Health * (1f + Armor)

SetDamage(float value)

уменьшает здоровье

возвращает true, если юнит погиб (Health <= 0)

формула урона: Health - value * Armor

Пример использования
csharp
using RPG;

Unit hero = new Unit("Alex");
Console.WriteLine(hero.Name);
Console.WriteLine(hero.GetRealHealth());

bool dead = hero.SetDamage(50f);
Console.WriteLine(dead ? "Юнит погиб" : "Юнит жив");