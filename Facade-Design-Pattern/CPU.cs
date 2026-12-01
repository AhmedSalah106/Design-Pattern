using System;
using System.Collections.Generic;
using System.Text;

namespace Facade_Design_Pattern
{
    public class CPU
    {
        public void Start()
        {
            Console.WriteLine("CPU is starting...");
        }
        public void Stop()
        {
            Console.WriteLine("CPU is stopping...");
        }
    }
}
