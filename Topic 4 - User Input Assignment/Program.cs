using System;

namespace Topic_4___User_Input_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Naika
            Part1();
            Console.ReadLine();
        }

        public static void Part1()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Part 1: Name, Age, and Salary");
            Console.WriteLine();

            string name;
            int age;
            double hourlyPay;

            Console.Write("Hello. What is your name? ");
            name = Console.ReadLine();
            
            Console.WriteLine();

            Console.WriteLine("Hi, " + name + "! How old are you?");
            Int32.TryParse(Console.ReadLine(), out age);

            Console.WriteLine();

            Console.WriteLine("So you're " + age + ", eh? Wow so young!");

            Console.WriteLine();

            Console.Write("How much do you make, " + name + "? ");
            Double.TryParse(Console.ReadLine(), out hourlyPay);

            Console.WriteLine();

            Console.WriteLine(hourlyPay.ToString("C") + "! I hope that's per hour and not per year!");
        }
    }
}
