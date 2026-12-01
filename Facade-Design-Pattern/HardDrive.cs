using System;
using System.Collections.Generic;
using System.Text;

namespace Facade_Design_Pattern
{
    public class HardDrive
    {
        public void Read()
        {
            Console.WriteLine("HardDrive is Reading...");
        }
        public void Stop()
        {
            Console.WriteLine("HardDrive is stopping...");
        }
    }
}
