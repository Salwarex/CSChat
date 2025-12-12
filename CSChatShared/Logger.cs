using System;
using System.IO;

namespace CSChat
{
    public class Logger
    {
        private static readonly string LogDirectory = "logs";
        private static string _from = "";
        private static string _fileName = Path.Combine(LogDirectory, $"{_from}log-{DateTime.Now:yyyyMMdd_HHmmss}.txt");

        public static void SetFrom(string from)
        {
            _from = $"{from}-";
            _fileName = Path.Combine(LogDirectory, $"{_from}log-{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        }
        
        public static void LocalMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Message(object message)
        {
            var prefix = $"[LOG {DateTime.Now}]";
            LogConsole(ConsoleColor.Green, prefix, message);
            LogFile($"{prefix}: {message}");
        }

        public static void Warning(object message)
        {
            var prefix = $"[WARN {DateTime.Now}]";
            LogConsole(ConsoleColor.Yellow, prefix, message);
            LogFile($"{prefix}: {message}");
        }

        public static void Error(int code, object message)
        {
            var prefix = $"[ERROR-{code} {DateTime.Now}]";
            LogConsole(ConsoleColor.Red, prefix, message);
            LogFile($"{prefix}: {message}");
        }

        private static void LogConsole(ConsoleColor color, object prefix, object message)
        {
            Console.ForegroundColor = color;
            Console.Write($"{prefix} ");
            Console.ResetColor();
            Console.Write("{0}\n", message);
        }

        private static void LogFile(object message)
        {
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
            
            File.AppendAllLines(_fileName, new []{message.ToString()});
        }
    }
}