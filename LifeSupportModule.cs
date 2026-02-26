using System;

namespace HomeWork4
{
    public class LifeSupportModule : StationModule
    {
        public LifeSupportModule(string name, double energy) : base(name, energy) { }

        public override void PerformDiagnostics()
        {
            Console.WriteLine("Checking oxygen levels… OK!");
        }
    }
}