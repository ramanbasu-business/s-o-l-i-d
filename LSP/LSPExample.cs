using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP
{
    public class LSPExample
    {
        public void Run()
        {
            Console.WriteLine("LSP example:");
            Console.WriteLine("A cash payment is expected.");
            Console.WriteLine("An online payment is expected.");
            Console.WriteLine();

            IPayment cashPayment = new CashPayment();
            cashPayment.ProcessPayment();


            IOnlinePayment onlinePayment = new OnlinePayment();
            onlinePayment.ConnectToGateway();
            onlinePayment.ProcessPayment();

        }
    }

    public interface IPayment
    {
        void ProcessPayment();
    }

    public interface IOnlinePayment: IPayment
    {
        void ConnectToGateway();
    }

    public class CashPayment : IPayment
    {
        public void ProcessPayment() 
        { 
        }
    }


    public class OnlinePayment: IOnlinePayment
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing online payment");
        }

        public void ConnectToGateway()
        {
            Console.WriteLine("Connecting to online payment gateway");
        }
    }
}
