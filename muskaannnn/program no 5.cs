
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _23011556_009
{
    internal class program_no_5
    {
        public void Run()
        {
            Console.WriteLine("enter a number from 1 to 10:");
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(num + "*" + i + "=" + (num * i));
            }

        }
    }
}