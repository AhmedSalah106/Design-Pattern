using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public class ShippingHandler : OrderHandler 
    {
        public override bool Handle(Order order)
        {
            if (!ProcessShipping(order))
            {
                Console.WriteLine("Shipping processing failed.");
                return false;
            }
            return _next == null || _next.Handle(order);    
        }
        private bool ProcessShipping(Order order)
        {
            // Implement shipping processing logic here
            return true; // Assuming shipping processing is successful for demonstration purposes
        }
    }
}
