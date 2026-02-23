using System;

namespace Topic_4___User_Input_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Naika
            Console.Title = "Topic 4 - User Input Assignment";
            Console.WriteLine("Welcome to the user input Assignment! Please follow the instructions and enter the requested information. Thanks!");
            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
            Console.Clear();

            Part1();
            Console.WriteLine();
            Part2();
            Console.ReadLine();
            Part3();
            Console.ReadLine();
            Part4();
            Console.ReadLine();
            Part5();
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
        public static void Part3()
        {
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine();
            Console.WriteLine("Part 3: Age in 5 Years");
            Console.WriteLine();

            string name;
            int age;

            Console.Write("Hello. What is your name? ");
            name = Console.ReadLine()!;

            Console.WriteLine();
            Console.Write("Hi, " + name + "! How old are you? ");
            Int32.TryParse(Console.ReadLine(), out age);

            Console.WriteLine();
            Console.WriteLine("Did you know that in five years you will be "
                + (age + 5) + " years old?");

            Console.WriteLine("And five years ago you were "
                + (age - 5) + "! Imagine that!");
        }
        public static void Part4()
        {
            Console.ResetColor();
            Console.ForegroundColor= ConsoleColor.DarkGray;
            Console.WriteLine();
            Console.WriteLine("Part 4: A Dumb Calculator");
            Console.WriteLine();

            double num1, num2, num3;
            double result;

            Console.Write("Enter first number: ");
            Double.TryParse(Console.ReadLine(), out num1);

            Console.Write("Enter second number: ");
            Double.TryParse(Console.ReadLine(), out num2);

            Console.Write("Enter third number: ");
            Double.TryParse(Console.ReadLine(), out num3);

            result = (num1 + num2 + num3) / 2;

            Console.WriteLine();
            Console.WriteLine("The result is: " + result);
        }
        public static void Part5()
        {
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Part 5: The Cash Register");
            Console.WriteLine();

            string item1Name, item2Name;
            double item1Price, item2Price;

            Console.Write("Enter the name of item 1: ");
            item1Name = Console.ReadLine()!;

            Console.Write("Enter the price of item 1: ");
            Double.TryParse(Console.ReadLine(), out item1Price);

            Console.Write("Enter the name of item 2: ");
            item2Name = Console.ReadLine()!;

            Console.Write("Enter the price of item 2: ");
            Double.TryParse(Console.ReadLine(), out item2Price);

            // Calculations
            double total = item1Price + item2Price;
            double discount = total * 0.20;
            double subtotal = total - discount;
            double tax = subtotal * 0.13;
            double finalTotal = subtotal + tax;

            Console.WriteLine();
            Console.WriteLine("Sales Receipt");
            Console.WriteLine("------------------------------");

            Console.WriteLine("Item 1:\t\t" + item1Name);
            Console.WriteLine("Price:\t\t" + item1Price.ToString("C"));

            Console.WriteLine("Item 2:\t\t" + item2Name);
            Console.WriteLine("Price:\t\t" + item2Price.ToString("C"));

            Console.WriteLine("==============================");

            Console.WriteLine("Total:\t\t" + total.ToString("C"));
            Console.WriteLine("Discount (20%):\t" + discount.ToString("C"));
            Console.WriteLine("Subtotal:\t" + subtotal.ToString("C"));
            Console.WriteLine("Tax (13%):\t" + tax.ToString("C"));

            Console.WriteLine("==============================");

            Console.WriteLine("Total Owed:\t" + finalTotal.ToString("C"));
        }
    }   

}