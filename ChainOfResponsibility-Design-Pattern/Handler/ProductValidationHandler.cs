using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public class ProductValidationHandler : OrderHandler
    {
        public override bool Handle(Order order)
        {
            bool isValid = ValidateProduct(order);
            if(!isValid)
            {
                Console.WriteLine("Invalid product.");
                return false;
            }
            return _next == null || _next.Handle(order);
        }



        private bool ValidateProduct(Order order)
        {
            // Implement product validation logic here
            // For example, check if the product exists in the inventory
            return true; // Assuming validation is successful for demonstration purposes
        }
    }
}
