using Decorator_Design_Pattern.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.ConcretecComponent
{
    public class BasicIceCream : IceCream
    {
        public override string GetDescription()
        {
            return "Basic Ice Cream";
        }

        public override double GetCost()
        {
            return 2.00;
        }
    }
}
