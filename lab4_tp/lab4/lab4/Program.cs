using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class Program
    {
        static void Main(string[] args)
        {
            //iter
            string[] names = { "анна", "борис", "виктор" };

            IIterator<string> iterator = new ArrayIterator<string>(names);

            while (iterator.HasNext())
            {
                string currentName = iterator.Next();
                Console.WriteLine(currentName);
            }

            //s
            Console.WriteLine();
            var order = new Ships(new PostShipping(), 2.5);
            Console.WriteLine($"почта: {order.GetCost()} руб."); 

            order.SetShippingStrategy(new SdekShipping());
            Console.WriteLine($"сдэк: {order.GetCost()} руб.");

            order.SetShippingStrategy(new PvzShipping());
            Console.WriteLine($"самовывоз: {order.GetCost()} руб.");

            Console.WriteLine();
            //rc
            IPaymentHandler mainCard = new MainCardHandler();
            IPaymentHandler backupCard = new BackupCardHandler();

            mainCard.SetNextHandler(backupCard);

            var ac = new Account
            {
                MainBalance = 200,  
                BackupBalance = 1000
            };
            mainCard.HandlePay(ac, 600);
        }
    }
}
