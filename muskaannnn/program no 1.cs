using System;


namespace _23011556_009
{
    internal class program_no_1
    {
        public void Run()
        {
            Console.WriteLine("enter a number:");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine(num + " is even ");
            }
            else
            {
                Console.WriteLine(num + " is odd ");
            }
        }
    }
}