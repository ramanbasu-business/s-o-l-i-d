using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.LSP
{
    public class NonLSPExample
    {
        public void Run()
        {
            Console.WriteLine("Non-LSP example:");
            Console.WriteLine("A cash payment is expected.");
            Console.WriteLine("An online payment is expected.");
            Console.WriteLine();

            var paymentProcessors = new CashPaymentProcessor();
            paymentProcessors.ProcessPayment(100.00m); // Fails with exception: Cash cannot be processed online
        }
    }

    public class PaymentProcessor
    {
        public virtual void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing payment of {amount:C}");
        }
    }

    // Violates LSP: Cash payments cannot be processed through an online API gateway
    public class CashPaymentProcessor: PaymentProcessor
    {
        public override void ProcessPayment(decimal amount)
        {
            throw new Exception("Cash cannot be processed online");
        }
    }
}
