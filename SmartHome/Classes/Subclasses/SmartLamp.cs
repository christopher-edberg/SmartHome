using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes.Subclasses
{
    public class SmartLamp : Appliance
    {
        public int Brightness { get; }
        public SmartLamp(string brand, string room, int brightness)
        : base(brand, room)
        {
            Brightness = brightness;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} lamp is on.");
        }
        public override double GetDailyEnergyUsage()
        {
            return 0.1;
        }
    }
}
