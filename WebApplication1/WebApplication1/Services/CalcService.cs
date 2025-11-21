using System;

namespace Backend1.Services
{
    public class CalcService : ICalcService
    {
        private readonly Random _random = new Random();

        public (int, int) GenerateNumbers()
        {
            var a = _random.Next(0, 11);
            var b = _random.Next(0, 11);
            return (a, b);
        }

        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public string Divide(int a, int b)
        {
            if (b == 0)
                return "Ошибка: деление на ноль!";
            return (a / b).ToString();
        }
    }
}