using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SpaceStation
{
    public class LifeSupportModule : StationModule
    {
        public double OxygenLevel { get; private set; }

        public LifeSupportModule(string name, double energyConsumption, double oxygenLevel)
            : base(name, energyConsumption)
        {
            OxygenLevel = oxygenLevel;
        }

        public override void PerformDiagnostics()
        {
            Console.WriteLine($"[{Name}] Diagnostics: oxygen level = {OxygenLevel}%");

            if (OxygenLevel < 95)
                Console.WriteLine($"[{Name}] WARNING: oxygen level is below normal!");
            else
                Console.WriteLine($"[{Name}] Oxygen level is within normal range.");
        }
    }
}
