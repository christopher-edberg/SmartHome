using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes
{
    public abstract class Appliance
    {
        public string Brand { get; }
        public string Room { get; }
        public bool IsOn { get; protected set; }
        protected Appliance(string brand, string room)
        {
            Brand = brand;
            Room = room;
            //bool is default false
        }
        public virtual string GetInfo()
        {
            return $"{Brand} is in {Room}.";
        }
        public virtual void TurnOn()
        {
            IsOn = true;
        }
        public virtual void TurnOff()
        {
            IsOn = false;
        }
        public abstract double GetDailyEnergyUsage();
    }

}
