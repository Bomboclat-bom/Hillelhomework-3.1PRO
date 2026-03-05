using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SpaceStation
{
    public class ScienceModule : StationModule
    {
        public List<string> ResearchProjects { get; private set; }

        public ScienceModule(string name, double energyConsumption)
            : base(name, energyConsumption)
        {
            ResearchProjects = new List<string>();
        }

        public override void Start()
        {
            base.Start();
            Console.WriteLine($"[{Name}] Calibrating microscopes and instruments...");
            Console.WriteLine($"[{Name}] Active research projects: {ResearchProjects.Count}");
        }

        public override void PerformDiagnostics()
        {
            Console.WriteLine($"[{Name}] Diagnostics: science equipment check.");
            Console.WriteLine($"[{Name}] Research projects loaded: {ResearchProjects.Count}");

            foreach (string project in ResearchProjects)
                Console.WriteLine($"  - {project}");
        }
    }
}
