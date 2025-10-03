namespace Factories;
using Vehicles;

public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}