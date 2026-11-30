using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator_Design_Pattern.Component
{
    public abstract class IceCream
    {
        public abstract string GetDescription();
        public abstract double GetCost();

        public override string ToString()
        {
            return $"Description: {GetDescription()}, Cost: {GetCost()}";
        }
    }
}
