using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public class SolarPanel : IEnergySource
    {
        private double _sunIntensity;
        private const double MaxOutputKw = 150.0;

        public SolarPanel(double sunIntensity)
        {
            _sunIntensity = sunIntensity;
        }

        public double GetOutput() => MaxOutputKw * _sunIntensity;
        public string EnergyType => "Solar";
    }
}
