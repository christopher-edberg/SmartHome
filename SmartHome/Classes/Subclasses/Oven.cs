namespace SmartHome.Classes.Subclasses
{
    public class Oven : Appliance
    {
        public int MaxTemperature { get; set; }

        public Oven(string brand,string room, int maxTemperature) : base(brand,room)
        {
            MaxTemperature = maxTemperature;
        }
        public sealed override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} oven starts heating up.");
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 2.5;
        }
    }

}
