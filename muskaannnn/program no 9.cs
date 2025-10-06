using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_009
{
    internal class program_no_9
    {
        public void Run()

        {
            int[] numbers = new int[10];
            int evenCount = 0;
            int oddCount = 0;

            Console.WriteLine("Enter 10 numbers:");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write("Enter number " + (i + 1) + ": ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());

                if (numbers[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            Console.WriteLine("\nTotal even numbers: " + evenCount);
            Console.WriteLine("Total odd numbers: " + oddCount);
        }
    }
}