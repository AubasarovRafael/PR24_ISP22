using System;

namespace AuroraStation
{
    public static class Navigation
    {
        public static (double X, double Y, double Z) GetCoordinates() => (124.5, -38.2, 405.0);

        public static double GetDistanceToBase()
        {
            var (x, y, z) = GetCoordinates();
            return Math.Round(Math.Sqrt(x * x + y * y + z * z), 2);
        }

        public static void PrintNavigationInfo()
        {
            var (x, y, z) = GetCoordinates();
            Console.WriteLine($"[Навигация] Координаты: ({x}; {y}; {z}). Расстояние до базы: {GetDistanceToBase()} км.");
        }
    }
}
