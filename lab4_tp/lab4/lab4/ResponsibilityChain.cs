using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public interface IPaymentHandler
    {
        void HandlePay(Account ac, double amount);
        void SetNextHandler(IPaymentHandler next);
    }

    public class MainCardHandler : IPaymentHandler
    {
        private IPaymentHandler _next;
        public void HandlePay(Account ac, double amount)
        {
            if (ac.MainBalance >= amount)
            {
                ac.MainBalance -= amount;
                Console.WriteLine("оплачено с основной карты");
            }
           else if (_next != null)
            {
                Console.WriteLine("недостаточно средств на основной карте," +
                    " пробуем с резервной");
                _next.HandlePay(ac, amount);

            }
        }

        public void SetNextHandler(IPaymentHandler nextHandler)
        {
            _next = nextHandler;
        }
    }

    public class BackupCardHandler : IPaymentHandler
    {
        private IPaymentHandler _next;
        public void HandlePay(Account ac, double amount)
        {
            if (ac.BackupBalance >= amount)
            {
                ac.BackupBalance -= amount;
                Console.WriteLine("оплачено с резервной карты");
            }
            else
            {
                Console.WriteLine("недостаточно средств на всех картах");
                _next.HandlePay(ac, amount);
            }
        }

        public void SetNextHandler(IPaymentHandler nextHandler)
        {
            _next = nextHandler;
        }
    }

    public class Account
    {
        public double MainBalance { get; set; }
        public double BackupBalance { get; set; }
    }

}
