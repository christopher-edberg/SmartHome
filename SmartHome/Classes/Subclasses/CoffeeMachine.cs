using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHome.Classes.Subclasses
{
    public class CoffeeMachine : Appliance, ISchedulable
    {
        public int CupsPerBrew { get; set; }
        public DateTime? NextRun { get; private set; }
        public CoffeeMachine(string brand, string room, int cupsPerBrew) : base(brand, room)
        {
            CupsPerBrew = cupsPerBrew;
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"{Brand} starts making coffeee.");
        }
        public override double GetDailyEnergyUsage()
        {
            // TODO: Returnera 0 tills vidare.
            return 0.3;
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
    }
}
