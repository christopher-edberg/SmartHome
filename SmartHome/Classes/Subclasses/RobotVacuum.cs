namespace SmartHome.Classes.Subclasses
{
    public class RobotVacuum : Appliance, ISchedulable
    {
        public int BatteryLevel { get; set; }

        public DateTime? NextRun { get; private set; }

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
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, Battery Level: {BatteryLevel} %";
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 0.4;
        }

        public void Schedule(DateTime time)
        {
            DateTime curr = DateTime.Now;
            int relative = DateTime.Compare(time,curr);
            if (relative < 1)
            {
                throw new ArgumentOutOfRangeException();
            }
            NextRun = time;
            Console.WriteLine($"{GetType().Name} scheduled for: {time}");
        }
    }
}
