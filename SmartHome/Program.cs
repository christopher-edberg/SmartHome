namespace SmartHome
{
    using SmartHome.Classes;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    class Program
    {
        static void Main()
        {
            List<Appliance> devices = new List<Appliance>();
            // TODO: Skapa en av varje apparat och lägg dem i devices.
            devices.Add(new Washer("LG","Laundry room",8));
            devices.Add(new Oven("Electrolux","Kitchen", 250));
            devices.Add(new Refrigerator("Samsung","Kitchen", 4));
            devices.Add(new RobotVacuum("Xiaomi","Living room", 80));
            devices.Add(new CoffeeMachine("Moccamaster","Kitchen", 6));

            RunMorningRoutine(devices);
            Console.WriteLine();
            ReportAllEnergy(devices);
        }
        static void RunMorningRoutine(List<Appliance> devices)
        {
            foreach (Appliance device in devices)
            {
                // TODO: Kontrollera typen med is.
                // Casta till rätt typ och anropa start- och stoppmetoden.

                device.TurnOn();
                device.TurnOff();
            }
        }
        static void ReportAllEnergy(List<Appliance> devices)
        {
            foreach (Appliance device in devices)
            {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.
                string info = device.GetInfo();
                double energy = device.GetDailyEnergyUsage();
                Console.WriteLine($"{device.GetType().Name} {info} Energy usage: {energy}");
            }
        }
    }

}
