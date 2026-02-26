using System;
using System.Collections.Generic;

namespace HomeWork4
{
    public class ScienceModule : StationModule
    {
        public List<string> ResearchProjects { get; set; }

       
        public ScienceModule(string name, double energyConsumption)
            : base(name, energyConsumption)
        {
            ResearchProjects = new List<string>(); 
        }

        public override void Start()
        {
            base.Start();
            Console.WriteLine("Preparing microscopes…");
        }

        public override void PerformDiagnostics()
        {
            Console.WriteLine("Running science module diagnostics…");
        }
    }
}