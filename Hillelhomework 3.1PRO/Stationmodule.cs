using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public abstract class StationModule
    {
        private double _energyConsumption;

        public string Name { get; init; }
        public bool IsRunning { get; private set; }

        protected StationModule(string name, double energyConsumption)
        {
            Name = name;
            _energyConsumption = energyConsumption;
            IsRunning = false;
        }

        public abstract void PerformDiagnostics();

        public virtual void Start()
        {
            IsRunning = true;
            Console.WriteLine($"[{Name}] Module online.");
        }

        public void Stop()
        {
            IsRunning = false;
            Console.WriteLine($"[{Name}] Module offline.");
        }

        public double GetEnergyConsumption() => _energyConsumption;
    }
}
