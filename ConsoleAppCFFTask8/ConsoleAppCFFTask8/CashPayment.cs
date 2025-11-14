using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCFFTask8
{
    public class CashPayment : IPayment
    {
        public double Amount { get; set; }
        public CashPayment(double amount)
        {
            Amount = amount;
        }
        public void GetPaymentInfo()
        {
            Console.WriteLine($"Sizin hazirki balansiniz:{Amount}");
        }

        public double Pay(double amount)
        {
            if (amount != null && amount > 0)
            {
                Amount -= amount;
            }
            else
            {
                Console.WriteLine("Zehmet olmasa duzgun qiymet daxil edin!");
            }
                return Amount;
        }
    }
}
