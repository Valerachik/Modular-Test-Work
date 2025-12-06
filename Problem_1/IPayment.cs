using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem_1
{
    interface IPayment
    {
        void Payment();
    }

    class SingleTicket : IPayment
    {
        public void Payment()
        {
            Console.WriteLine("Ви оплатили проїзд разовим квитком");
        }

    }
    class Cards : IPayment
    {
        public void Payment()
        {
            Console.WriteLine("Ви оплатили проїзд транспортною карткою");
        }
    }
    
    class MonthlyTravelCard : IPayment
    {
        public void Payment()
        {
            Console.WriteLine("Ви оплатили проїзд проїзним");
        }
    }

    class ConcessionCards : IPayment
    {
        public void Payment()
        {
            Console.WriteLine("Ви сіли на транспортний засіб за пільговим квитком");
        }
    }

    class PublicTransport
    {
        private IPayment payment;
        public void SetPayStrategy(IPayment Payment)
        {
            payment = Payment;
        }
        public void ProcessTicket()
        {
            if (payment == null)
            {
                Console.WriteLine("Будь ласка, оберіть метод оплати");
                return;
            }
            payment.Payment();
        }
    }
}
