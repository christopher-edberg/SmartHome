namespace SmartHome
{
    using SmartHome.Classes;
    using System;
    using System.Collections.Generic;
    class Program
    {
        static void Main()
        {
            List<object> devices = new List<object>();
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
        static void RunMorningRoutine(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen med is.
                // Casta till rätt typ och anropa start- och stoppmetoden.

                if (device is Washer)
                {
                    Washer washer = (Washer)device;
                    washer.TurnOn();
                    washer.TurnOff();
                }
                else if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.TurnOn();
                    oven.TurnOn();
                }
                else if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.TurnOn();
                    refrigerator.TurnOff();
                }
                else if(device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.TurnOn();
                    robotVacuum.TurnOff();
                }
                else if (device is CoffeeMachine) //Changed in part 2.2
                {
                    CoffeeMachine coffeeMachine = (CoffeeMachine)device;
                    coffeeMachine.TurnOn();
                    coffeeMachine.TurnOff();
                }
            }
        }
        static void ReportAllEnergy(List<object> devices)
        {
            foreach (object device in devices)
            {
                // TODO: Kontrollera typen och casta.
                // Anropa rätt metod för att skriva ut energiförbrukningen.
                if (device is Washer washer)
                {
                    washer.PrintWashEnergy();
                }
                else if (device is Oven)
                {
                    Oven oven = (Oven)device;
                    oven.PrintHeatingEnergy();
                }
                else if (device is Refrigerator)
                {
                    Refrigerator refrigerator = (Refrigerator)device;
                    refrigerator.PrintCoolingEnergy();
                }
                else if(device is RobotVacuum)
                {
                    RobotVacuum robotVacuum = (RobotVacuum)device;
                    robotVacuum.PrintCleaningEnergy();
                }
                else if (device is CoffeeMachine) //Changed in part 2.3
                {
                    CoffeeMachine coffeeMachine= (CoffeeMachine)device;
                    coffeeMachine.PrintBrewingEnergy();
                }
            }
        }
    }

}
