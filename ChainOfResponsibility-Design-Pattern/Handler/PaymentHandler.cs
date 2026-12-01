using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public class PaymentHandler : OrderHandler
    {
        public override bool Handle(Order order)
        {
            if (!ProcessPayment(order))
            {
                Console.WriteLine("Payment processing failed.");
                return false;
            }
            return _next == null || _next.Handle(order);
        }

        private bool ProcessPayment(Order order)
        {
            // Implement payment processing logic here
            return true; // Assuming payment processing is successful for demonstration purposes
        }
    }
}
