namespace SmartHome
{
    using SmartHome.Classes;
    using SmartHome.Controller;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    class Program
    {
        static void Main()
        {
            SmartHomeController controller = new SmartHomeController();
            controller.AddDevice(new Washer("LG", "Laundry room", 8));
            controller.AddDevice(new RobotVacuum("Xiaomi", "Living room", 80));
            controller.AddDevice(new Refrigerator("Samsung", "Kitchen", 4));
            controller.AddDevice(new CoffeeMachine("Moccamaster", "Kitchen", 6));
            controller.AddDevice(new Oven("Electrolux", "Kitchen", 250));
            controller.AddDevice(new GamingConsole("Sony","Living room", 256));
            // TODO: Lägg till Refrigerator, Oven, RobotVacuum och CoffeeMachine.
            controller.PrintStatusReport();
            controller.TurnOnAll();
            controller.PrintStatusReport();
            double total = controller.GetTotalDailyEnergyUsage();
            Console.WriteLine($"Total daily energy usage: {total:F1} kWh");
            controller.TurnOffAll();
            controller.PrintStatusReport();


        }

    }
}

/*
 * static void RunMorningRoutine(List<Appliance> devices)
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
*/