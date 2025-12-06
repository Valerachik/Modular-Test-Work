using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var son = new Son();
            var mom = new Mom();
            var dad = new Dad();

            son.SetWalkTheDog(mom); 
            mom.SetWalkTheDog(dad);

            son.IsBusyAtSchool = false;
            son.HandleRequest();

            son.IsBusyAtSchool = true;
            mom.CanWalk = true;
            son.HandleRequest();

            son.IsBusyAtSchool = true;
            mom.CanWalk = false;
            son.HandleRequest();

            Console.ReadKey();
        }
    }
}
