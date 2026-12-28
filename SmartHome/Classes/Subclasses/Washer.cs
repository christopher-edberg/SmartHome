using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes.Subclasses
{
    public class Washer : Appliance, ISchedulable
    {
        public int CapacityKg { get; set; }
        public DateTime? NextRun { get; private set; }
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
        public override string GetInfo()
        {
            return $"{base.GetInfo()}, capacity: {CapacityKg} kg";
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 1.2;
        }
        public void Schedule(DateTime time)
        {
            DateTime curr = DateTime.Now;
            int relative = DateTime.Compare(time,curr);
            if (relative < 1)
            {
                throw new ArgumentOutOfRangeException();
            }
            NextRun = time;
            Console.WriteLine($"{GetType().Name} scheduled for: {time}");
        }
    }
}
