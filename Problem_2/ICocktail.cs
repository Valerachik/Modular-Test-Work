using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Problem_2
{
    public interface ICocktail
    {
        void Drink();
        string GetName();
    }
    public interface IVendingMachine
    {
        ICocktail CreateCocktail();
    }

    public class AlcoholicCocktail : ICocktail
    {
        private string Name;
        public AlcoholicCocktail(string name)
        {
            Name = name;
        }
        public void Drink()
        {
            Console.WriteLine($"Ви п'єте алкогольний коктейль: {Name}.");
        }
        public string GetName()
        {
            return Name;
        }
    }

    public class NonAlcoholicCocktail : ICocktail
    {
        private string Name;
        public NonAlcoholicCocktail(string name) 
        {
            Name = name;
        } 
        public void Drink()
        {
            Console.WriteLine($"Ви п'єте безалкогольний коктейль: {Name}");
        }
        public string GetName()
        {
            return Name;
        }
    }

    public class AlcoholicMachine : IVendingMachine
    {
        public ICocktail CreateCocktail()
        {
            return new AlcoholicCocktail("Космополітен");
        }

    }
    public class NonAlcoholicMachine : IVendingMachine
    {
        public ICocktail CreateCocktail()
        {
            return new NonAlcoholicCocktail("Безалкогольна Маргарита");
        }
    }
}
