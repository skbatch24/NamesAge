using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NamesAge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names=new string[5];
            int[] ages=new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter name");
                names[i] = Console.ReadLine();
                Console.WriteLine("Enter age");
                ages[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Names and ages are");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Name is "+names[i]);
                Console.WriteLine("Age is "+ages[i]);
            }
        }
    }
}
