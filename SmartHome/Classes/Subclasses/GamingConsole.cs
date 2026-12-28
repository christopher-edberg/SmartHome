using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes.Subclasses
{

    public class GamingConsole : Appliance
    {
        public int StorageGb { get; set; }
        public GamingConsole(string brand, string room, int storageGb) :
            base(brand, room)
        {
            StorageGb = storageGb;
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} gaming console starts.");
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, storage capacity: {StorageGb} Gb";
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 1.0;
        }
    }

}
