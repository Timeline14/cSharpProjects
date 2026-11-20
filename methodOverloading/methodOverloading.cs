using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method_overloading
{
     class Program
    { 
        void Add(int x)
        {
            Console.WriteLine(x);
        }
         int Add(int x, int y)
        {
            int z = x + y;
           Console.WriteLine(z);
            return z;
        }
        static string Add(string x, int y,int z)
        {
            Console.WriteLine(x + y + z);
            return x + y + z;
        }

        static void Main(string[] args)
        {
            Program obj = new Program();//calling non-static method

            obj.Add(2);
            Console.WriteLine(obj.Add(3,2));
            
            Add("2.4", 3, 4);//static method calling
        }
    }
}
