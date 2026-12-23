using System;

namespace AuroraStation
{
    public static class Cargo
    {
        public static int GetContainerCount() => 42;

        public static double GetTotalWeight() => 1850.5;

        public static bool IsOverloaded() => GetTotalWeight() > 2000.0;

        public static void PrintCargoInfo()
        {
            string status = IsOverloaded() ? "ПЕРЕГРУЗ" : "В норме";
            Console.WriteLine($"[Грузовой отсек] Контейнеров: {GetContainerCount()} шт., Общий вес: {GetTotalWeight()} т. Статус: {status}");
        }
    }
}
