using System;
using System.Collections.Generic;

namespace ConsoleAppElectricityBill
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // 1) ELECTRICITY BILL PROGRAM
            

            Console.WriteLine("Enter Customer ID:");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Customer Name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Units Consumed:");
            int units = int.Parse(Console.ReadLine());

            double chargePerUnit;

            if (units <= 199)
                chargePerUnit = 1.20;
            else if (units < 400)
                chargePerUnit = 1.50;
            else if (units < 600)
                chargePerUnit = 1.80;
            else
                chargePerUnit = 2.00;

            double amount = units * chargePerUnit;
            double surcharge = 0;

            if (amount > 400)
                surcharge = amount * 0.15;

            double netAmount = amount + surcharge;

            Console.WriteLine("\nCustomer IDNO : " + id);
            Console.WriteLine("Customer Name : " + name);
            Console.WriteLine("Unit Consumed : " + units);
            Console.WriteLine("Amount Charges @ $" + chargePerUnit + " per unit : " + amount.ToString("F2"));
            Console.WriteLine("Surcharge Amount : " + surcharge.ToString("F2"));
            Console.WriteLine("Net Amount Paid By the Customer : " + netAmount.ToString("F2"));

            
            // 2) FREQUENCY OF ELEMENTS
            

            Console.WriteLine("\nEnter number of elements:");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];
            Dictionary<int, int> freq = new Dictionary<int, int>();

            for (int i = 0; i < n; i++)
            {
                Console.Write($"element - {i} : ");
                arr[i] = int.Parse(Console.ReadLine());

                if (freq.ContainsKey(arr[i]))
                    freq[arr[i]]++;
                else
                    freq[arr[i]] = 1;
            }

            Console.WriteLine("\nFrequency of all elements of array:");
            foreach (var item in freq)
            {
                Console.WriteLine(item.Key + " occurs " + item.Value + " times");
            }

            
            // 3) UNIQUE ELEMENTS
            

            Console.WriteLine("\nThe unique elements found in the array are :");
            foreach (var item in freq)
            {
                if (item.Value == 1)
                    Console.WriteLine(item.Key);
            }

            Console.ReadLine(); 
        }
    }
}
