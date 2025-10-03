namespace Factories;
using Vehicles;

public class BusFactory : VehicleFactory
{
    private int seats;
    private string fuelType;

    public BusFactory(int seats, string fuelType)
    {
        this.seats = seats;
        this.fuelType = fuelType;
    }

    public override IVehicle CreateVehicle()
    {
        return new Bus(seats, fuelType);
    }
}