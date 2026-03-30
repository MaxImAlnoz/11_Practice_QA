using System;

namespace HarvestApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                try
                {
                    Console.Write("Урожайность (кг/м²): ");
                    double yield = double.Parse(Console.ReadLine());

                    Console.Write("Ширину (м): ");
                    double width = double.Parse(Console.ReadLine());

                    Console.Write("Длину (м): ");
                    double length = double.Parse(Console.ReadLine());

                    Console.Write("Введите точность (кол-во знаков): ");
                    int precision = int.Parse(Console.ReadLine());

                    double result = CalculateHarvest(yield, width, length, precision);

                    Console.WriteLine($"Урожай: {result} кг");
                }
                catch (Exception ex)
                {
                    Console.WriteLine( ex.Message);
                }

                Console.WriteLine("Нажмите Enter для повтора или Ctrl+C для выхода...");
            }
        }

        public static double CalculateHarvest(double yield, double width, double length, int precision)
        {
            if (yield < 0 || width < 0 || length < 0)
                throw new ArgumentException("Значения не могут быть отрицательными");

            double result = yield * width * length;

            return Math.Round(result, precision);
        }
    }
}