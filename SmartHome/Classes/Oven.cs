namespace SmartHome.Classes
{
    public class Oven
    {
        public string Brand { get; set; }
        public int MaxTemperature { get; set; }

        public Oven(string brand, int maxTemperature)
        {
            Brand = brand;
            MaxTemperature = maxTemperature;
        }
        public void TurnOn() { Console.WriteLine($"Start in : {GetType().Name}"); }
        public void TurnOff() { Console.WriteLine($"Stop in : {GetType().Name}"); }
        public void PrintHeatingEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 2.5 kWh per day."); }
        
    }
}
