class RemoteControlCar
{   
    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }

    public RemoteControlCar() 
    {
        Battery = 100;
        Distance = 0;
    }

    private byte Battery { get; set; }
    private ushort Distance { get; set; }
    
    public string DistanceDisplay()
    {
        return $"Driven {Distance} meters";
    }

    public string BatteryDisplay()
    {
        if (Battery == 0) {
            return "Battery empty";
        }
        return $"Battery at {Battery}%";
    }

    public void Drive()
    {
        if (Battery == 0) 
        {
            return;
        }

        Battery -= 1;
        Distance += 20;
        
    }
}
