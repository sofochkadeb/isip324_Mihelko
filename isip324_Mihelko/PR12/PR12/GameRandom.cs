using System;

namespace PR12
{
    // Единый генератор случайных чисел на всё приложение
    public static class GameRandom
    {
        private static readonly Random _random = new Random();

        // Случайное число от 0 до maxValue-1
        public static int Next(int maxValue) => _random.Next(maxValue);

        // Случайное число от minValue до maxValue-1
        public static int Next(int minValue, int maxValue) => _random.Next(minValue, maxValue);

        // Случайное дробное число от 0.0 до 1.0
        public static double NextDouble() => _random.NextDouble();
    }
}
