using System;

namespace AuroraStation
{
    public static class Communications
    {
        public static string FormatSignal(string message) => $"[СИГНАЛ АВРОРЫ]: {message.ToUpper()}";

        public static bool IsConnectionStable() => true;

        public static void PrintCommStatus()
        {
            string status = IsConnectionStable() ? "Стабильная" : "Нестабильная";
            Console.WriteLine($"[Связь] Соединение: {status}. {FormatSignal("Станция на связи")}");
        }
    }
}
