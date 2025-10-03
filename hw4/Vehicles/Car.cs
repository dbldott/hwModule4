namespace Vehicles;
public class Car : IVehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public string FuelType { get; set; }

    public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public void Drive()
    {
        Console.WriteLine($"Car {Brand} {Model} is driving.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Refueling {Brand} {Model} with {FuelType}.");
    }
}