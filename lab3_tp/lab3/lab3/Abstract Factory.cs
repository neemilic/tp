using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public interface Ipayment
    {
        void pay(int sum);
    }

    public interface ICredit
    {
        void credit(int month);
    }

    public class SberPayment : Ipayment
    {
        public void pay(int sum)
        {
            Console.WriteLine($"списано {sum} рублей с Сбербанка");
        }
    }

    public class AlfaPayment : Ipayment
    {
        public void pay(int sum)
        {
            Console.WriteLine($"списано {sum} рублей с Альфа банка");
        }
    }

    public class SberCredit : ICredit
    {
        public void credit(int month)
        {
            Console.WriteLine($"оформлен кредит на {month} месяца в Сбербанке");
        }
    }

    public class AlfaCredit : ICredit
    {
        public void credit(int month)
        {
            Console.WriteLine($"оформлен кредит на {month} месяца в Альфа банке");
        }
    }

    public interface IBankFactory
    {
        Ipayment payment();
        ICredit credit();
    }

    public class SberFactory : IBankFactory
    {
        public ICredit credit()
        {
            return new SberCredit();
        }

        public Ipayment payment()
        {
            return new SberPayment();
        }
    }

    public class AlfaFactory : IBankFactory
    {
        public ICredit credit()
        {
            return new AlfaCredit();
        }

        public Ipayment payment()
        {
            return new AlfaPayment();
        }
    }

    public class Bank
    {
        private Ipayment _payment;
        private ICredit _credit;

        public Bank (IBankFactory factory)
        {
            _payment = factory.payment();
            _credit = factory.credit();
        }
        public void MakePayment(int sum)
        {
            _payment.pay(sum);
        }

        public void TakeCredit(int month)
        {
            _credit.credit(month);
        }
    }
}
