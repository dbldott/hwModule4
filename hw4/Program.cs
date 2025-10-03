using Vehicles;
using System;
using Factories;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose vehicle type: 1-Car, 2-Motorcycle, 3-Truck, 4-Bus");
        string choice = Console.ReadLine();
        VehicleFactory factory = null;

        switch (choice)
        {
            case "1":
                Console.Write("Enter brand: ");
                string brand = Console.ReadLine();
                Console.Write("Enter model: ");
                string model = Console.ReadLine();
                Console.Write("Enter fuel type: ");
                string fuel = Console.ReadLine();
                factory = new CarFactory(brand, model, fuel);
                break;
            case "2":
                Console.Write("Enter type (Sport/Tour): ");
                string type = Console.ReadLine();
                Console.Write("Enter engine capacity (cc): ");
                int capacity = int.Parse(Console.ReadLine());
                factory = new MotorcycleFactory(type, capacity);
                break;
            case "3":
                Console.Write("Enter load capacity (tons): ");
                double load = double.Parse(Console.ReadLine());
                Console.Write("Enter number of axles: ");
                int axles = int.Parse(Console.ReadLine());
                factory = new TruckFactory(load, axles);
                break;
            case "4":
                Console.Write("Enter number of seats: ");
                int seats = int.Parse(Console.ReadLine());
                Console.Write("Enter fuel type: ");
                string busFuel = Console.ReadLine();
                factory = new BusFactory(seats, busFuel);
                break;
            default:
                Console.WriteLine("Invalid choice.");
                return;
        }

        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
}