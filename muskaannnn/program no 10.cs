using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_009
{
    internal class program_no_10
    {
        public void Run()
        {
            int[] numbers = new int[10];

            Console.WriteLine("Enter 10 integers:");
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("\nEnter a number to search: ");
            int searchNum = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == searchNum)
                {
                    found = true;
                    Console.WriteLine($"Number found at position {i + 1} in the array.");
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Number not found in the array.");
            }
        }
    }
}