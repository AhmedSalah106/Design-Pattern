using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter_Design_Pattern
{
    public class Car : IVehicle
    {
        public void Start()
        {
            Console.WriteLine("Car started.");
        }

        public void SoundHorn()
        {
            Console.WriteLine("Car horn sounding.");
        }

        public void Accelerate()
        {
            Console.WriteLine("Car accelerating.");
        }

        public void Brake()
        {
            Console.WriteLine("Car braking.");
        }
    }
}
