namespace SmartHome.Classes
{
    public class RobotVacuum
    {
        public string Brand { get; set; }
        public int BatteryLevel { get; set; }
        public RobotVacuum(string brand, int batteryLevel)
        {
            Brand = brand;
            BatteryLevel = batteryLevel;
        }
        public void TurnOn() {       Console.WriteLine($"Start in : {GetType().Name}"); }
        public void TurnOff() {        Console.WriteLine($"Stop in : {GetType().Name}"); }
        public void PrintCleaningEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 0.4 kWh per day."); }
    }
}
