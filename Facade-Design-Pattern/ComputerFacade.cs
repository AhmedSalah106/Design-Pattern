using System;
using System.Collections.Generic;
using System.Text;

namespace Facade_Design_Pattern
{
    public class ComputerFacade
    {
        private CPU _cpu;
        private Memory _memory;
        private HardDrive _hardDrive;
        public ComputerFacade()
        {
            _cpu = new CPU();
            _memory = new Memory();
            _hardDrive = new HardDrive();
        }

        public void StartComputer()
        {
            _cpu.Start();
            _memory.Load();
            _hardDrive.Read();
            Console.WriteLine("Computer is starting...");
        }


        public void StopComputer()
        {
            _hardDrive.Stop();
            _memory.Stop();
            _cpu.Stop();
            Console.WriteLine("Computer is stopping...");
        }
    }
}
