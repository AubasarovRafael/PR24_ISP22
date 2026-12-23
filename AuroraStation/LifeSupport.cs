using System;

namespace AuroraStation
{
    public static class LifeSupport
    {
        public static double GetOxygenLevel() => 98.5;

        public static double GetTemperature() => 21.3;

        public static void PrintStatus()
        {
            bool isNormal = GetOxygenLevel() >= 90.0 && GetTemperature() >= 18.0 && GetTemperature() <= 25.0;
            Console.WriteLine($"[Жизнеобеспечение] Кислород: {GetOxygenLevel()}%, Температура: {GetTemperature()}°C. Статус: {(isNormal ? "НОРМА" : "ТРЕВОГА")}");
        }
    }
}