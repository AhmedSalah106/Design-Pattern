using System;
using System.Collections.Generic;
using System.Text;

namespace Decorator-.Component{
    public class IceCream : IComponent
{
    public string GetDescription()
    {
        return "Ice Cream";
    }
    public double GetCost()
    {
        return 2.00;
    }
}
}
