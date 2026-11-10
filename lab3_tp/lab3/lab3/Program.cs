using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            Singleton s2 = Singleton.Instance;

            MistDirector director = new MistDirector();
            IMistBuilder Builder = new WinterMistBuilder();
            director.ConstructMist(Builder);
            Mist Mist = Builder.BuildMist();
            Mist.Show();

            PaymentFactory factory;

            factory = new SbpFactory();
            factory.PaySum(1000);

            factory = new CashFactory();
            factory.PaySum(500);

            Console.WriteLine();




            IBankFactory sberFactory = new SberFactory();
            Bank sber = new Bank(sberFactory);


            sber.MakePayment(5000);
            sber.TakeCredit(12);
            Console.WriteLine();

            IBankFactory alfaFactory = new AlfaFactory();
            Bank alfa = new Bank(alfaFactory);

            alfa.MakePayment(1000);
            alfa.TakeCredit(19);


        }
    }
}
