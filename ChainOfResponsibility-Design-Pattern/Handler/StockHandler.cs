using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public class StockHandler : OrderHandler
    {

        public override bool Handle(Order order)
        {
            if(!CheckStock(order))
            {
                Console.WriteLine("Insufficient stock.");
                return false;
            }
            return _next == null || _next.Handle(order);
        }

        private bool CheckStock(Order order)
        {
            // Implement stock checking logic here
            // For example, check if the product is in stock
            return true; // Assuming sufficient stock for demonstration purposes
        }
    }
}
