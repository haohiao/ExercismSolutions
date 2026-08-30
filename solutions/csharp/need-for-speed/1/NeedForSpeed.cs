class RemoteControlCar
{

    public RemoteControlCar(int speed, int battery_drain)
    {
        Speed = speed;
        BatteryDrain = battery_drain;
        Battery = 100;
        Distance = 0;
    }

    public int Speed { get; set; }
    public int BatteryDrain { get; set; }
    public int Battery { get; set; }
    public int Distance { get; private set; }

    public bool BatteryDrained()
    {
        return Battery == 0 || Battery < BatteryDrain;
    }

    public int DistanceDriven()
    {
        return Distance;
    }

    public void Drive()
    {
        if (Battery < BatteryDrain)
        {
            return;
        }

        Distance += Speed;
        Battery -= BatteryDrain;

    }

    public static RemoteControlCar Nitro()
    {
        return new RemoteControlCar(50, 4);
    }
}

class RaceTrack
{
    public RaceTrack(int distance)
    {
        Distance = distance;
    }

    public int Distance { get; set; }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        return car.Speed * (100 / car.BatteryDrain) >= Distance;
    }
}
