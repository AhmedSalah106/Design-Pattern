using Decorator_Design_Pattern.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.Decorator
{
    public class Sprinkles : IceCreamDecorator
    {
        public Sprinkles(IceCream iceCream) : base(iceCream)
        {
        }

        public override string GetDescription() =>
            base.GetDescription() + ", Sprinkles";

        public override double GetCost() =>
            base.GetCost() + 0.50;
    }
}
