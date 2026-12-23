using System;

namespace AuroraStation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ПУЛЬТ КОСМИЧЕСКОЙ СТАНЦИИ «АВРОРА» ===");
            Console.WriteLine("Сводный отчёт по подсистемам:\n");

            LifeSupport.PrintStatus();
            Navigation.PrintNavigationInfo();
            Cargo.PrintCargoInfo();
            Communications.PrintCommStatus();

            Console.WriteLine("\nВсе системы проверены.");
        }
    }
}
