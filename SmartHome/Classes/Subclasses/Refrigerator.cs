namespace SmartHome.Classes.Subclasses
{
    public class Refrigerator : Appliance
    {
        public int Temperature { get; set; }
        public Refrigerator(string brand, string room, int temperature) : base(brand, room)
        {
            Temperature = temperature;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} refridgerator starts cooling.");
        }
        public override void TurnOff()
        {
            base.TurnOff();
            Console.WriteLine($"Stop in : {GetType().Name}");
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 3.6;
        }
    }
}
