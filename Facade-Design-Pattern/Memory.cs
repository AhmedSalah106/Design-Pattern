using System;
using System.Collections.Generic;
using System.Text;

namespace Facade_Design_Pattern
{
    public class Memory
    {
        public void Load()
        {
            Console.WriteLine("Memory is Loading...");
        }
        public void Stop()
        {
            Console.WriteLine("Memory is stopping...");
        }
    }
}
