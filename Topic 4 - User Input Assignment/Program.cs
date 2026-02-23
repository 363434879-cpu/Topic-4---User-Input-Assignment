using System;

namespace Topic_4___User_Input_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Naika
            Console.Title = "Topic 4 - User Input Assignment";

            Part1();
            Console.WriteLine();
            Part2();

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
            Console.Write("Hi, " + name + "! How old are you? ");
            Int32.TryParse(Console.ReadLine(), out age);

            Console.WriteLine();
            Console.WriteLine("So you're " + age + ", eh? That's not old at all!");

            Console.WriteLine();
            Console.Write("How much do you make, " + name + "? ");
            Double.TryParse(Console.ReadLine(), out hourlyPay);

            Console.WriteLine();
            Console.WriteLine(hourlyPay.ToString("C") + "! I hope that's per hour and not per year!");
        }

        public static void Part2()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();
            Console.WriteLine("Part 2: More User Input of Data");
            Console.WriteLine();

            string firstName;
            string lastName;
            string login;
            int grade;
            int studentID;
            double average;

            Console.WriteLine("Please enter the following information so I can sell it for a profit!");
            Console.WriteLine();

            Console.Write("First name: ");
            firstName = Console.ReadLine();

            Console.Write("Last name: ");
            lastName = Console.ReadLine();

            Console.Write("Grade (9-12): ");
            Int32.TryParse(Console.ReadLine(), out grade);

            Console.Write("Student ID: ");
            Int32.TryParse(Console.ReadLine(), out studentID);

            Console.Write("Login: ");
            login = Console.ReadLine();

            Console.Write("Average: ");
            Double.TryParse(Console.ReadLine(), out average);

            // Round to nearest tenth
            average = Math.Round(average, 1);
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine();
            Console.WriteLine("Your information:");
            Console.WriteLine("Login:\t\t" + login);
            Console.WriteLine("ID:\t\t" + studentID);
            Console.WriteLine("Name:\t\t" + lastName + ", " + firstName);
            Console.WriteLine("Average:\t" + average + "%");
            Console.WriteLine("Grade:\t\t" + grade);
        }
    }
}