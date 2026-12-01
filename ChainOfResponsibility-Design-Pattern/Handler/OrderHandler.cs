using System;
using System.Collections.Generic;
using System.Text;

namespace ChainOfResponsibility_Design_Pattern.Handler
{
    public abstract class OrderHandler : IOrderHandler
    {
        public IOrderHandler? _next;

        public void SetNext(IOrderHandler handler)
        {
            _next = handler;
        }

        public abstract bool Handle(Order order);
    }
}
