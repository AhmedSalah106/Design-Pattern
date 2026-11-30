using Decorator_Design_Pattern.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.Decorator
{
    public class FruiteMix : IceCreamDecorator
    {
        public FruiteMix(IceCream iceCream) : base(iceCream) { }

        public override string GetDescription() =>
            base.GetDescription() + ", Fruit Mix";

        public override double GetCost() =>
            base.GetCost() + 1.00;
    }
}
