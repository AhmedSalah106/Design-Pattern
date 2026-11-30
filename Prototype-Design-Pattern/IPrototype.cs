using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype_Design_Pattern
{
    public interface IPrototype<T>
    {
        T Clone(); 
    }
}
