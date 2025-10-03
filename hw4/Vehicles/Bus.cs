namespace Vehicles;
public class Bus : IVehicle
{
    public int Seats { get; set; }
    public string FuelType { get; set; }

    public Bus(int seats, string fuelType)
    {
        Seats = seats;
        FuelType = fuelType;
    }

    public void Drive()
    {
        Console.WriteLine($"Bus with {Seats} seats is driving.");
    }

    public void Refuel()
    {
        Console.WriteLine($"Refueling bus with {FuelType}.");
    }
}