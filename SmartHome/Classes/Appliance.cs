using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public class Appliance
    {
        public string Brand { get; }
        public string Room { get; }
        public bool IsOn { get; protected set; }
        public Appliance(string brand, string room)
        {
            Brand = brand;
            Room = room;
            //bool is default false
            // TODO: Spara märke och rum. Apparaten ska vara avstängd.
        }
        public virtual string GetInfo()
        {
            return $"{Brand} is in {Room}.";
            // TODO: Returnera märke och rum, t.ex. "LG in Laundry room".
        }
        public virtual void TurnOn()
        {
            IsOn = true;
            // TODO: Sätt IsOn till true.
        }
        public virtual void TurnOff()
        {
            IsOn = false;
            // TODO: Sätt IsOn till false.
        }
        public virtual double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 0.0;
        }
    }

}
