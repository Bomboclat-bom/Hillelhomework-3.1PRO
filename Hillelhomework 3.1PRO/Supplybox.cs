using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpaceStation
{
    public class SupplyBox
    {
        public string Contents { get; private set; }
        public double WeightKg { get; private set; }

        public SupplyBox(string contents, double weightKg)
        {
            Contents = contents;
            WeightKg = weightKg;
        }

        public SupplyBox()
        {
            Contents = "Empty";
            WeightKg = 0;
        }

        public override string ToString() => $"[{Contents} | {WeightKg} kg]";
    }
}
