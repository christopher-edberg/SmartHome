namespace SmartHome.Classes
{
    public class RobotVacuum : Appliance
    {
        public int BatteryLevel { get; set; }
        public RobotVacuum(string brand, string room, int batteryLevel) : base(brand, room)
        {
            BatteryLevel = batteryLevel;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} RobotVacuum starts cleaning.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"Stop in : {GetType().Name}");
        }
        public void PrintCleaningEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 0.4 kWh per day."); }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Battery Level: {BatteryLevel} %";
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 0.4;
        }
    }
}
