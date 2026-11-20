using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverRideEx
{
    class BaseClass
    {
        public virtual void showOverride()
        {
            Console.WriteLine("This is the base class");
        }
    }
    class DerivedClass : Program
    {
        public override void showOverride()
        {
            Console.WriteLine("And This is child class");
        }
    }
    internal class Program
    {
        public virtual void showOverride()
        {
            Console.WriteLine("This is the base class");
        }
        static void Main(string[] args)
        {
            Program p1 = new Program();
            p1.showOverride();
            Program p2 = new DerivedClass();
            p2.showOverride();
        }
    }
    
}
