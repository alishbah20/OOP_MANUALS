using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        pizza_points(5, 20);
        Console.WriteLine("--------");
        pizza_points(3, 10);

        Console.ReadLine(); 
    }

    static void pizza_points(int minOrders, int minPrice)
    {
        
        string filePath = @"D:\sem2\OOP LAB\WEEK1\LAB 04\unsolved4\Customers.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File not found!");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
           
            string name = line.Split(' ')[0];

            int startIndex = line.IndexOf('[') + 1;
            int endIndex = line.IndexOf(']');
            string pricesString = line.Substring(startIndex, endIndex - startIndex);

            string[] pricesArray = pricesString.Split(',');

            int qualifyingOrders = 0;

            foreach (string p in pricesArray)
            {
                if (int.TryParse(p.Trim(), out int price))
                {
                    if (price >= minPrice)
                    {
                        qualifyingOrders++;
                    }
                }
            }

            if (qualifyingOrders >= minOrders)
            {
                Console.WriteLine($"* {name}");
            }
        }
    }
}