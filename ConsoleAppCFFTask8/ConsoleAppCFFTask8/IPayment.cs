using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCFFTask8
{
    public interface IPayment
    {
        public void GetPaymentInfo();
        public double Pay(double amount);
    }
}
