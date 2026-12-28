using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public class CoffeeMachine
    {
        public string Brand { get; set; }
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand, int cupsPerBrew)
        {
            Brand = brand;
            CupsPerBrew = cupsPerBrew;
        }
        public void TurnOn() { Console.WriteLine($"Start in : {GetType().Name}"); }
        public void TurnOff() { Console.WriteLine($"Stop in : {GetType().Name}"); }
        public void PrintBrewingEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 0.3 kWh per day."); }
    }
}
