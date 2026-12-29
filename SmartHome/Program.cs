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

            controller.PrintStatusReport();
            controller.TurnOnAll();
            controller.PrintStatusReport();

            double total = controller.GetTotalDailyEnergyUsage();
            Console.WriteLine($"Total daily energy usage: {total:F1} kWh");
            Console.WriteLine(Environment.NewLine);

            controller.TurnOffAll();
            controller.PrintStatusReport();        

            controller.ScheduleAllSchedulableDevices(DateTime.Now.AddHours(2));

            Console.WriteLine(Environment.NewLine);
            {
                Appliance device = new Washer("LG", "Laundry room", 8);
                device.TurnOn();
                Console.WriteLine(device.IsOn);
            }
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
