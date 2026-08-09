# 📘 Домашнее задание: Строки — методы обработки строк в C#

## Описание проекта

В рамках задания реализовано шесть независимых методов, каждый из которых выполняет отдельную операцию со строками.  
Методы названы в соответствии с выполняемыми действиями и содержат примеры проверки в методе `Main`.

Проект выполнен в консольном приложении в пространстве имён `StringsHomeWork`.

---

## 🔹 Задание 1 — Конкатенация строк

Метод
`ConcatenateStrings`

Назначение
Принимает две строки и возвращает их конкатенацию.

Сигнатура
```csharp
public static string ConcatenateStrings(string first, string second)
Пример использования
csharp
Console.WriteLine(ConcatenateStrings("Hello", "World"));
##🔹 Задание 2 — Форматированное приветствие
Метод
GreetUser

Назначение
Принимает имя и возраст, возвращает форматированную строку вида:

Код
Hello, [Name]!
You are [Age] years old.
Используется интерполяция строк и escape‑последовательность \n.

Сигнатура
csharp
public static string GreetUser(string name, int age)
Пример использования
csharp
Console.WriteLine(GreetUser("Alex", 22));
##🔹 Задание 3 — Информация о строке
Метод
GetStringInfo

Назначение
Возвращает строку с информацией:

количество символов;

строка в верхнем регистре;

строка в нижнем регистре.

Используются методы класса string.

Сигнатура
csharp
public static string GetStringInfo(string input)
Пример использования
csharp
Console.WriteLine(GetStringInfo("Example"));
##🔹 Задание 4 — Первые 5 символов строки
Метод
GetFirstFiveCharacters

Назначение
Возвращает первые 5 символов строки.
Если строка короче — возвращает её целиком.

Используется метод Substring.

Сигнатура
csharp
public static string GetFirstFiveCharacters(string input)
Пример использования
csharp
Console.WriteLine(GetFirstFiveCharacters("Programming"));
##🔹 Задание 5 — Объединение массива строк через StringBuilder
Метод
BuildSentenceFromArray

Назначение
Принимает массив строк и возвращает экземпляр StringBuilder, содержащий объединённые элементы массива через пробел.

Используется метод Append.

Сигнатура
csharp
public static StringBuilder BuildSentenceFromArray(string[] words)
Пример использования
csharp
string[] words = { "This", "is", "a", "sentence" };
Console.WriteLine(BuildSentenceFromArray(words).ToString());
##🔹 Задание 6 — Замена слов в строке
Метод
ReplaceWords

Назначение
Принимает строку и два слова: слово для поиска и слово для замены.
Возвращает строку, в которой все вхождения первого слова заменены вторым.

Используется метод Replace.

Сигнатура
csharp
public static string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
Пример использования
csharp
string result = ReplaceWords("Hello world", "world", "universe");
Console.WriteLine(result);