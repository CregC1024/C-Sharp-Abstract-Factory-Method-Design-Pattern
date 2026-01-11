using System;

public enum CarType
{
    MICRO, MINI, LUXURY
}

public enum Location
{
    DEFAULT, USA, INDIA
}

public abstract class Car
{
    protected Car(CarType model, Location location)
    {
        Model = model;
        Location = location;
    }

    public CarType Model { get; }
    public Location Location { get; }

    public abstract void Construct();

    public override string ToString()
    {
        return $"CarModel - {Model} located in {Location}";
    }
}

public class LuxuryCar : Car
{
    public LuxuryCar(Location location) : base(CarType.LUXURY, location)
    {
        Construct();
    }

    public override void Construct()
    {
        Console.WriteLine("Connecting to luxury car");
    }
}

public class MicroCar : Car
{
    public MicroCar(Location location) : base(CarType.MICRO, location)
    {
        Construct();
    }

    public override void Construct()
    {
        Console.WriteLine("Connecting to Micro Car ");
    }
}

public class MiniCar : Car
{
    public MiniCar(Location location) : base(CarType.MINI, location)
    {
        Construct();
    }

    public override void Construct()
    {
        Console.WriteLine("Connecting to Mini car");
    }
}

public class INDIACarFactory
{
    public static Car BuildCar(CarType model)
    {
        switch (model)
        {
            case CarType.MICRO:
                return new MicroCar(Location.INDIA);

            case CarType.MINI:
                return new MiniCar(Location.INDIA);

            case CarType.LUXURY:
                return new LuxuryCar(Location.INDIA);

            default:
                return null;
        }
    }
}

public class DefaultCarFactory
{
    public static Car BuildCar(CarType model)
    {
        switch (model)
        {
            case CarType.MICRO:
                return new MicroCar(Location.DEFAULT);

            case CarType.MINI:
                return new MiniCar(Location.DEFAULT);

            case CarType.LUXURY:
                return new LuxuryCar(Location.DEFAULT);

            default:
                return null;
        }
    }
}

public class USACarFactory
{
    public static Car BuildCar(CarType model)
    {
        switch (model)
        {
            case CarType.MICRO:
                return new MicroCar(Location.USA);

            case CarType.MINI:
                return new MiniCar(Location.USA);

            case CarType.LUXURY:
                return new LuxuryCar(Location.USA);

            default:
                return null;
        }
    }
}

public class CarFactory
{
    private CarFactory()
    {
    }

    public static Car BuildCar(CarType type)
    {
        Location location = Location.INDIA;

        switch (location)
        {
            case Location.USA:
                return USACarFactory.BuildCar(type);

            case Location.INDIA:
                return INDIACarFactory.BuildCar(type);

            default:
                return DefaultCarFactory.BuildCar(type);
        }
    }
}

public class AbstractDesign
{
    public static void Main(string[] args)
    {
        Console.WriteLine(CarFactory.BuildCar(CarType.MICRO));
        Console.WriteLine(CarFactory.BuildCar(CarType.MINI));
        Console.WriteLine(CarFactory.BuildCar(CarType.LUXURY));
    }
}
