using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{

    public interface IPayment
    {
        void Pay(int sum);

    }

    public class Sbp : IPayment
    {
        public void Pay(int sum)
        {
            Console.WriteLine($"оплачено {sum} рубля через СБП");
        }
    }

    public class Cash : IPayment
    {
        public void Pay(int sum)
        {
            Console.WriteLine($"оплачено {sum} рубля наличными");
        }
    }

    abstract public class PaymentFactory
    {
        public abstract IPayment CreatePayment();
        public void PaySum(int sum)
        {
            IPayment payment = CreatePayment();
            payment.Pay(sum);
        }
    }

    public class SbpFactory : PaymentFactory
    {
        public override IPayment CreatePayment()
        {
            return new Sbp();
        }
    }

    public class CashFactory : PaymentFactory
    {
        public override IPayment CreatePayment()
        {
            return new Cash();
        }
    }

}
