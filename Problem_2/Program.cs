using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Problem_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.Write("Введіть ваш вік: ");
            string Age = Console.ReadLine();
            if (int.TryParse(Age, out int age))
            {
                IVendingMachine machine;
                if (age >= 18)
                {
                    Console.WriteLine("Вік пітверджено, використовуємо автомат з алкогольними напоями"); 
                    machine = new AlcoholicMachine();
                }
                else
                {
                    Console.WriteLine("Ви ще не повнолітній, використовуємо автомат з неалкогольними напоями"); 
                    machine = new NonAlcoholicMachine();
                }
                ICocktail myDrink = machine.CreateCocktail();
                myDrink.Drink();
            }
            else
            {
                Console.WriteLine("Будь ласка, введіть коректне число.");
                Console.WriteLine("END");
            }
            Console.ReadKey();
        }
    }
   
}
