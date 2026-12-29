using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes.Subclasses
{
    internal class Aircondition : Appliance, ISchedulable
    {

        public int TargetTemp { get; set; }
        public DateTime? NextRun { get; private set; }
        public Aircondition(string brand, string room, int targetTemp) : base(brand, room)
        {
            TargetTemp = targetTemp;
        }

        public void Schedule(DateTime time)
        {
            DateTime curr = DateTime.Now;
            int relative = DateTime.Compare(time, curr);
            if (relative < 1)
            {
                throw new ArgumentOutOfRangeException();
            }
            NextRun = time;
            Console.WriteLine($"{GetType().Name} scheduled for: {time}");
        }

        public override double GetDailyEnergyUsage()
        {
            return 2.0;
        }
        public override string GetInfo()
        {
            return $"{Brand} is in {Room}, target temperature: {TargetTemp}";
            // TODO: Returnera märke och rum, t.ex. "LG in Laundry room".
        }
    }
}
