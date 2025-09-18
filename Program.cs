using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace ConsoleApp_Quiz_Q3
{
    public delegate void MyEventHandler(string message);

    public class Notifier
    {
        public event MyEventHandler MessageEvent;

        public void SendMessage(string message)
        {
            if (MessageEvent != null)
                MessageEvent(message);
        }
    }

    public class Q3_DelegatesEvents
    {
        static void LogMessageToConsole(string message)
        {
            Console.WriteLine($"Console Log: {message}");
        }

        static void LogMessageToFile(string message)
        {
            File.AppendAllText("log.txt", $"File Log: {message}\n");
        }

        public static void Run()
        {
            Console.WriteLine("\n--- Q3: Delegates and Events ---");

            Notifier notifier = new Notifier();

            notifier.MessageEvent += LogMessageToConsole;
            notifier.MessageEvent += LogMessageToFile;

            notifier.SendMessage("Hello World!");
            notifier.SendMessage("Event system working...");

            Console.WriteLine("Messages sent. Check console and log.txt file.");
        }
    }
}
