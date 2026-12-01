using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public interface IOrderHandler
    {
        void SetNext(IOrderHandler handler);
        bool Handle(Order order);
    }
}
