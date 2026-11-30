using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter_Design_Pattern
{
    public class Bicycle
    {
        public void Start()
        {
            Console.WriteLine("Bicycle started.");
        }
        public void RingBell()
        {
            Console.WriteLine("Bicycle bell ringing.");
        }
        public void Pedal()
        {
            Console.WriteLine("Bicycle pedaling.");
        }
        public void Brake()
        {
            Console.WriteLine("Bicycle braking.");
        }
    }
}
