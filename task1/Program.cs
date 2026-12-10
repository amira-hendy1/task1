using System;
using System.Collections.Generic;
namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Store Invoice
            const decimal SmallItemPrice = 25m;
            const decimal LargeItemPrice = 35m;
            const decimal TaxRate = 0.14m;

            Console.Write("Enter Customer Name: ");
            string customerName = Console.ReadLine() ?? "";

            Console.Write("Enter Number of Small Items: ");
            int smallItems = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Enter Number of Large Items: ");
            int largeItems = int.Parse(Console.ReadLine() ?? "0");

            decimal subtotal = (smallItems * SmallItemPrice) + (largeItems * LargeItemPrice);
            decimal tax = subtotal * TaxRate;
            decimal finalTotal = subtotal + tax;

            Console.WriteLine($"Customer Name  :{customerName}");
            Console.WriteLine($"Subtotal:{subtotal:C2}");
            Console.WriteLine($"Tax(14%):{tax:C2}");
            Console.WriteLine($"Final Total:{finalTotal:C2}");
            #endregion

            #region Student List 
            List<string> students = new List<string>();
            students.Add("Mai");
            students.Add("kaled");
            students.Add("Amira");
            students.Insert(1, "Ahmed");
            students.Remove("Mona");
            students.Sort();
            Console.WriteLine("Students: " + string.Join(", ", students));
            Console.WriteLine("Total Students: " + students.Count);
            #endregion

            #region Dictionary
            Dictionary<int, string> studentData = new Dictionary<int, string>();
            studentData.Add(101, "Mai");
            studentData.Add(102, "khaled");
            studentData.Add(103, "Amira");
            Console.Write("Enter Student ID: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            if (studentData.ContainsKey(id))
            {
                Console.WriteLine($"Student Name: {studentData[id]}");
            }
            else
            {
                Console.WriteLine("Student ID not found");
            }
            #endregion



        }
    }
}
