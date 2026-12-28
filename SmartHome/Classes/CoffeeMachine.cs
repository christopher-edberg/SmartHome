using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public class CoffeeMachine : Appliance
    {
        public int CupsPerBrew { get; set; }

        public CoffeeMachine(string brand,string room, int cupsPerBrew) : base(brand,room)
        {
            CupsPerBrew = cupsPerBrew;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} starts making coffeee.");
        }
        public void PrintBrewingEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 0.3 kWh per day."); }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 0.3;
        }
    }
}
