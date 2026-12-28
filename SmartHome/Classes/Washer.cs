using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public class Washer : Appliance
    {
        public int CapacityKg { get; set; }
        public Washer(string brand,string room, int capacityKg): 
            base(brand,room)
        {
            CapacityKg = capacityKg;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} washer starts a washing program.");
        }
        public void PrintWashEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 1.2 kWh per day."); }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 1.2;
        }
    }
}
