namespace RPG
{
    public struct Interval
    {
        private static Random _random = new Random();

        public float Min { get; }
        public float Max { get; }

        public Interval(int minValue, int maxValue)
        {
            // Проверка отрицательных значений
            if (minValue < 0)
            {
                Console.WriteLine("Некорректные данные: minValue < 0. Установлено значение 0.");
                minValue = 0;
            }

            if (maxValue < 0)
            {
                Console.WriteLine("Некорректные данные: maxValue < 0. Установлено значение 0.");
                maxValue = 0;
            }

            // Если min > max → меняем местами
            if (minValue > maxValue)
            {
                Console.WriteLine("Некорректные данные: minValue > maxValue. Значения поменяны местами.");
                (minValue, maxValue) = (maxValue, minValue);
            }

            // Если равны → увеличиваем max на 10
            if (minValue == maxValue)
            {
                Console.WriteLine("Некорректные данные: minValue == maxValue. Max увеличен на 10.");
                maxValue += 10;
            }

            Min = minValue;
            Max = maxValue;
        }

        public float Get()
        {
            return (float)(_random.NextDouble() * (Max - Min) + Min);
        }
    }

}
