namespace SmartHome
{
    using SmartHome.Classes;
    using SmartHome.Classes.Subclasses;
    using SmartHome.Controller;
    using System;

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
            controller.AddDevice(new Aircondition("Daikin", "Hallway", 22));
            // TODO: Lägg till Refrigerator, Oven, RobotVacuum och CoffeeMachine.
            controller.PrintStatusReport();
            controller.TurnOnAll();

            controller.PrintStatusReport();
            double total = controller.GetTotalDailyEnergyUsage();
            Console.WriteLine($"Total daily energy usage: {total:F1} kWh");
            controller.TurnOffAll();
            controller.PrintStatusReport();

            Washer w = new Washer("LG", "Laundry room", 8);
            var date1 = new DateTime(2027, 5, 1, 8, 30, 52);
            var date2 = new DateTime(2026, 12, 28, 19, 30, 52);
            //w.Schedule(date2);
            //controller.ScheduleAllSchedulableDevices(date2);
            controller.ScheduleAllSchedulableDevices(DateTime.Now.AddHours(2));
            Console.WriteLine("\n\n\n");

            {
                Appliance device = new Washer("LG", "Laundry room", 8);
                device.TurnOn();
                Console.WriteLine(device.IsOn);
            }

            Console.WriteLine("\n\n");


        }
        static void TestReferences()
        {
            Washer washer = new Washer("LG", "Laundry room", 8);
            Appliance appliance = washer;
            ISchedulable schedulable = washer;
            object obj = washer;
            DateTime time = DateTime.Now.AddHours(2);

            appliance.TurnOn();
            Console.WriteLine(washer.IsOn);
            schedulable.Schedule(time);
            Console.WriteLine(washer.NextRun == time);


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