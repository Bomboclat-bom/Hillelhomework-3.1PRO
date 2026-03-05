using SpaceStation;


Console.WriteLine("   SPACE STATION MANAGEMENT SYSTEM v2.0  ");


using var log = new StationLog("station_log.txt");
log.Write("System startup initiated.");

var lifeSupport = new LifeSupportModule(
    name: "Alpha Life Support",
    energyConsumption: 45.0,
    oxygenLevel: 98.5
);

var scienceModule = new ScienceModule(
    name: "Beta Science Lab",
    energyConsumption: 30.0
);

scienceModule.ResearchProjects.Add("Crystal growth in microgravity");
scienceModule.ResearchProjects.Add("Cosmic ray flux measurement");

Console.WriteLine(" Starting all modules ");
StationModule[] modules = { lifeSupport, scienceModule };

foreach (StationModule module in modules)
{
    module.Start();
    Console.WriteLine();
}

log.Write($"All {modules.Length} modules started.");

Console.WriteLine(" Running diagnostics ");
foreach (StationModule module in modules)
{
    module.PerformDiagnostics();
    Console.WriteLine($"  Energy usage : {module.GetEnergyConsumption():F1} kW");
    Console.WriteLine($"  Running      : {module.IsRunning}\n");
}

log.Write("Diagnostics complete.");

Console.WriteLine(" Energy audit ");

IEnergySource[] energySources =
{
    new SolarPanel(sunIntensity: 0.85),
    new NuclearReactor(ratedPowerKw: 500.0)
};

double totalPower = 0;
foreach (IEnergySource source in energySources)
{
    double output = source.GetOutput();
    Console.WriteLine($"  {source.EnergyType,-8} → {output,7:F1} kW");
    totalPower += output;
}

double totalDemand = 0;
foreach (StationModule m in modules)
    totalDemand += m.GetEnergyConsumption();

Console.WriteLine($"  {"Total",-8} → {totalPower,7:F1} kW generated");
Console.WriteLine($"  {"Demand",-8} → {totalDemand,7:F1} kW required");
Console.WriteLine($"  {"Surplus",-8} → {totalPower - totalDemand,7:F1} kW\n");

log.Write($"Energy audit: generated={totalPower:F1} kW, required={totalDemand:F1} kW");

Console.WriteLine(" Cargo hold operations ");

var cargoHold = new StorageUnit<SupplyBox>(unitName: "Cargo Hold A", capacity: 5);
cargoHold.AddItem(new SupplyBox("Water purification tablets", 2.5));
cargoHold.AddItem(new SupplyBox("Emergency ration (3 days)", 4.1));
cargoHold.AddItem(new SupplyBox("Spare O2 tank", 8.3));

SupplyBox firstItem = cargoHold.GetItem(0);
Console.WriteLine($"  First item: {firstItem}");

SupplyBox emptyBox = cargoHold.CreateDefaultItem();
Console.WriteLine($"  Default item: {emptyBox}");
Console.WriteLine($"  Capacity: {cargoHold.Count}/{cargoHold.Capacity}\n");

log.Write($"Cargo hold '{cargoHold.UnitName}': {cargoHold.Count} items stored.");

Console.WriteLine(" Shutdown sequence ");
foreach (StationModule module in modules)
    module.Stop();

log.Write("All modules stopped. Shutdown complete.");


Console.WriteLine("   Simulation complete. Log saved.        ");
