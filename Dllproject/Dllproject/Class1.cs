using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace dllproject
{
    public class Primenumber
    {
        public static void Nain(String[] args)
        {
            int k = 0;
            Console.WriteLine("Enter a number");
            string number = Console.ReadLine();
            int num = int.Parse(number);
            if (num == 0 || num == 1)
            {
                Console.WriteLine("not a prime number");
            }
            else
            {
                for (int i = 0; i < num; i++)
                {
                    if (num % i == 0)
                    {
                        k++;
                    }
                    if (k > 1)
                    {
                        Console.WriteLine($"{number} is not a prime number");
                    }
                }
            }
        }


    }
}
