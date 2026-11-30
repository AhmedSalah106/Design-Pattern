using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter_Design_Pattern
{
    public class BicycleAdapter : IVehicle
    {
        private readonly Bicycle _bicycle;
        public BicycleAdapter(Bicycle bicycle)
        {
            _bicycle = bicycle;
        }
        public void Start()
        {
            _bicycle.Start();
        }
        public void SoundHorn()
        {
            _bicycle.RingBell();
        }
        public void Accelerate()
        {
            _bicycle.Pedal();
        }
        public void Brake()
        {
            _bicycle.Brake();
        }   
    }
}
