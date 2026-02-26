using System;

namespace HomeWork4
{
    public abstract class StationModule
    {
        private double _energyConsumption;

        public string Name { get; init; }
        public bool IsRunning { get; protected set; }

        public StationModule(string name, double energyConsumption)
        {
            Name = name;
            _energyConsumption = energyConsumption;
            IsRunning = false;
        }

        public abstract void PerformDiagnostics();

        public virtual void Start()
        {
            IsRunning = true;
            Console.WriteLine($"{Name} module started.");
        }
    }
}