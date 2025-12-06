using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            PublicTransport transport = new PublicTransport();

            transport.SetPayStrategy(new MonthlyTravelCard());
            transport.ProcessTicket();
            transport.SetPayStrategy(new ConcessionCards());
            transport.ProcessTicket();
            transport.SetPayStrategy(new Cards());
            transport.ProcessTicket();
            transport.SetPayStrategy(new SingleTicket());
            transport.ProcessTicket();

            Console.ReadKey();
        }
    }
}
