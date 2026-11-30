using Decorator_Design_Pattern.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.Decorator
{
    public class ChocolateChips : IceCreamDecorator
    {
        public ChocolateChips(IceCream iceCream) : base(iceCream) { }
        public override string GetDescription() =>
            base.GetDescription() + ", Chocolate Chips";

        public override double GetCost() =>
            base.GetCost() + 0.75;
    }
}
