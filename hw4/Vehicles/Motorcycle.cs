namespace Vehicles;

public class Motorcycle : IVehicle
{
    public string Type { get; set; }
    public int EngineCapacity { get; set; }

    public Motorcycle(string type, int engineCapacity)
    {
        Type = type;
        EngineCapacity = engineCapacity;
    }

    public void Drive()
    {
        Console.WriteLine($"Motorcycle ({Type}, {EngineCapacity}cc) is riding.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Refueling motorcycle ({Type}).");
    }
}