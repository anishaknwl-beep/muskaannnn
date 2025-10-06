using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_009
{
    internal class program_no_6
    {
        public void Run()


        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int factorial = 1;
            int i = 1;

            while (i <= number)
            {
                factorial *= i;
                i++;
            }

            Console.WriteLine($"Factorial of {number} is: {factorial}");
        }
    }
}