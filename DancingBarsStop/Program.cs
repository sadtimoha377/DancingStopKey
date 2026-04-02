using System;
using System.Threading;
using System.Threading.Tasks;

namespace Threads
{
    internal class Program
    {
        static object lockObj = new object();
        static Random rand = new Random();

        static bool stop = false;
        static bool pause = false;

        static async Task Main(string[] args)
        {
            Console.CursorVisible = false;

            Console.Write("Enter amount of progress-bars: ");
            int count = int.Parse(Console.ReadLine());

            Console.WriteLine("Press enter to start bars dance!");
            Console.ReadLine();

            Task[] tasks = new Task[count];

            for (int i = 0; i < count; i++)
            {
                int index = i;

                tasks[i] = Task.Run(() =>
                {
                    ProgressBar(index);
                });
            }

            Task.Run(Control);

            await Task.WhenAll(tasks);

            Console.SetCursorPosition(0, count + 2);
            Console.WriteLine("Bars are very tired, they're finished dancing!");
        }

        static void ProgressBar(int line)
        {
            int progress = 0;
            int speed = rand.Next(50, 150);
            ConsoleColor color = (ConsoleColor)rand.Next(1, 15);

            while (progress <= 100 && !stop)
            {
                while (pause)
                {
                    Thread.Sleep(50);
                }

                lock (lockObj)
                {
                    Console.SetCursorPosition(0, line);
                    Console.ForegroundColor = color;

                    string bar = "";

                    for (int i = 0; i < progress / 5; i++)
                    {
                        bar += "#";
                    }

                    Console.Write("[" + bar + "] " + progress + "%   ");
                }

                progress++;
                Task.Delay(speed).Wait();
            }
        }
        static void Control()
        {
            while (!stop)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Spacebar)
                {
                    pause = !pause;
                }

                if (key == ConsoleKey.Escape)
                {
                    stop = true;
                }
            }
        }
    }
}
