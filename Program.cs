using System;

namespace StopwatchApp
{
    class Program
    {
        static void Main (string[] args)
        {
            Menu();
           
        }


        static void Menu ()
        {
            Console.Clear();
            System.Console.WriteLine("S - Segundo = 10s = 10 segundos");
            System.Console.WriteLine("M - Minuto = 1m = 1 minuto");
            System.Console.WriteLine("0 - Sair");
            System.Console.WriteLine("Quanto tempo deseja contar?");
            string data = Console.ReadLine().ToLower();
            char type  = char.Parse(data.Substring(data.Length -1,1));
            int time = int.Parse(data.Substring(0,data.Length -1));
            int multiplier = 60;

            if(type == 'm')
            {
                multiplier = 60;
            }
            if(type == 0)
            {
                Environment.Exit(0);
            }
            PreStart(time * multiplier);
        }

        static void PreStart(int time)
        {
            Console.Clear();
            System.Console.WriteLine("Ready...");
            Thread.Sleep(1000);
            Console.Clear();
            System.Console.WriteLine("Set...");
            Thread.Sleep(1000);
            Console.Clear();
            System.Console.WriteLine("Go...");
            Thread.Sleep(2500);
            Start(time);
        }


        static void Start(int time)
        {
            
            int currentTime = 0;

            while (currentTime != time)
            {
                Console.Clear();
                
                currentTime++;
                Console.WriteLine(currentTime);
                Thread.Sleep(2500);
            }
            Console.Clear();
            System.Console.WriteLine("Stopwatch finalizado!");

        }



    }
    
}