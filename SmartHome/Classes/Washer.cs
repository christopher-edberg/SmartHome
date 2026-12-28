using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public class Washer
    {
        public string Brand { get; set; }
        public int CapacityKg { get; set; }
        public Washer(string brand, int capacityKg)
        {
            Brand = brand;
            CapacityKg = capacityKg;
        }

        public void TurnOn() { Console.WriteLine($"Start in : {GetType().Name}"); }
        public void TurnOff() { Console.WriteLine($"Stop in : {GetType().Name}"); }
        public void PrintWashEnergy() { Console.WriteLine($"{Brand} {GetType().Name} uses 1.2 kWh per day."); }
    }
}
