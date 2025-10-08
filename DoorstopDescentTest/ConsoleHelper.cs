using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Doorstop
{
    public static class ConsoleHelper
    {
        private const int ATTACH_PARENT_PROCESS = -1;

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        private static extern bool FreeConsole();

        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int dwProcessId);

        public static void OpenConsole()
        {
            // Versuche an Parent-Konsole anzuhängen (falls Spiel von Konsole gestartet wurde),
            // sonst neue Konsole anlegen.
            if (!AttachConsole(ATTACH_PARENT_PROCESS))
                AllocConsole();

            // stdout/err/in auf Standardstreams umleiten
            var stdout = Console.OpenStandardOutput();
            var writer = new StreamWriter(stdout) { AutoFlush = true };
            Console.SetOut(writer);
            Console.SetError(writer);

            try
            {
                var stdin = Console.OpenStandardInput();
                Console.SetIn(new StreamReader(stdin));
            }
            catch { /* kein Input nötig */ }

            // Unity-Logs auch in die Konsole leiten (optional)
            //Application.logMessageReceived += UnityLogToConsole;

            //Console.WriteLine("[MOD] Console opened.");
            
            //Console.SetOut(TextWriter.Null);
            //Console.SetError(TextWriter.Null);
            
            Application.logMessageReceived += (condition, stackTrace, type) =>
            {
                if (type == LogType.Exception || type == LogType.Error)
                    File.AppendAllText("foobar_doorstop_errors.log", $"[{type}] {condition}\n{stackTrace}\n");
            };
        }

        public static void CloseConsole()
        {
            Application.logMessageReceived -= UnityLogToConsole;
            Console.WriteLine("[MOD] Console closing.");
            FreeConsole();
        }

        private static void UnityLogToConsole(string condition, string stackTrace, LogType type)
        {
            Console.WriteLine($"[{type}] {condition}");
            if (type == LogType.Exception || type == LogType.Error)
                Console.WriteLine(stackTrace);
        }
    }
}