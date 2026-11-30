using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter_Design_Pattern
{
    public interface IVehicle
    {
        void Start();
        void SoundHorn();
        void Accelerate();
        void Brake();
    }
}
