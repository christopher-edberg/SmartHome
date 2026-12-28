namespace SmartHome.Classes
{
    public class Refrigerator
    {
        public string Brand { get; set; }
        public int Temperature { get; set; }
        public Refrigerator(string brand, int temperature)
        {
            Brand = brand;
            Temperature = temperature;
        }
        public void TurnOn() { Console.WriteLine($"Start in : {GetType().Name}"); }
        public void TurnOff() { Console.WriteLine($"Stop in : {GetType().Name}"); }
        public void PrintCoolingEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 3.6 kWh per day."); }
    }
}
