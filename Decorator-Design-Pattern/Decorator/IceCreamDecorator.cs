using Decorator_Design_Pattern.Component;
using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.Decorator
{
    public class IceCreamDecorator:IceCream
    {
        protected IceCream _iceCream;
        public IceCreamDecorator(IceCream iceCream)
        {
            _iceCream = iceCream;
        }
        public override string GetDescription()
        {
            return _iceCream.GetDescription();
        }
        public override double GetCost()
        {
            return _iceCream.GetCost();
        }
    }
}
