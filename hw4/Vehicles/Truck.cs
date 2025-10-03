namespace Vehicles;

public class Truck : IVehicle
{
    public double LoadCapacity { get; set; }
    public int Axles { get; set; }

    public Truck(double loadCapacity, int axles)
    {
        LoadCapacity = loadCapacity;
        Axles = axles;
    }

    public void Drive()
    {
        Console.WriteLine($"Truck with {LoadCapacity} tons and {Axles} axles is driving.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Refueling truck with {LoadCapacity} tons capacity.");
    }
}