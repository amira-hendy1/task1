using System;
using System.Collections.Generic;

namespace CarpetCleaning____Search
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const decimal SmallItemPrice = 25m;
            const decimal LargeItemPrice = 35m;
            const decimal TaxRate = 0.06m;

            Console.WriteLine("Enter number of small room:");
            int smallRooms = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter number of large room:");
            int largeRooms = int.Parse(Console.ReadLine());

            decimal smallCost = smallRooms * SmallItemPrice;
            decimal largeCost = largeRooms * LargeItemPrice;
            decimal cost = smallCost + largeCost;
            decimal tax = cost * TaxRate;
            decimal total = cost + tax;

            Console.WriteLine("Estimate for carpet cleaning service");
            Console.WriteLine($"Number of small carpets: {smallRooms}");
            Console.WriteLine($"Number of large carpets: {largeRooms}");
            Console.WriteLine($"Price per small room: {SmallItemPrice:C}");
            Console.WriteLine($"Price per large room: {LargeItemPrice:C}");
            Console.WriteLine($"Cost: {cost:C}");
            Console.WriteLine($"Tax: {tax:C}");
            Console.WriteLine($"Total estimate: {total:C}");
            Console.WriteLine($"This estimate is valid for 30 days:");

            Console.WriteLine();
            Console.WriteLine("----------------------------------------------");

            int X = 10;
            int Y = 20;
            Console.WriteLine($"Equation: {X} + {Y} = {(X + Y):C}");
        }
    }
}