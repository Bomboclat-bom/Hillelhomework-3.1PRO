using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public class NuclearReactor : IEnergySource
    {
        private double _ratedPowerKw;

        public NuclearReactor(double ratedPowerKw)
        {
            _ratedPowerKw = ratedPowerKw;
        }

        public double GetOutput() => _ratedPowerKw;
        public string EnergyType => "Nuclear";
    }
}
