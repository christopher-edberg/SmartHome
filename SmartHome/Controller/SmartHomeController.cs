using SmartHome.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace SmartHome.Controller
{
    public class SmartHomeController
    {
        private readonly List<Appliance> _devices = new List<Appliance>();
        public void AddDevice(Appliance device)
        {
            // TODO: Lägg till apparaten i _devices.
            _devices.Add(device);
        }
        public void TurnOnAll()
        {
            foreach (Appliance device in _devices)
            {
                device.TurnOn();
            }
            // TODO: Starta alla apparater.
        }
        public void TurnOffAll()
        {
            foreach (Appliance device in _devices)
            {
                device.TurnOff();
            }
            // TODO: Stäng av alla apparater.
        }
        public void PrintStatusReport()
        {
            Console.WriteLine();
            foreach (Appliance device in _devices)
            {
                string info = device.GetInfo();
                Console.WriteLine($"{info}, IsOn: {device.IsOn}");
            }
            Console.WriteLine();
            // TODO: Skriv ut GetInfo() och IsOn för varje apparat.
        }
        public double GetTotalDailyEnergyUsage()
        {
            double totalEnergy = 0.0;
            // TODO: Summera GetDailyEnergyUsage() för alla apparater.
            // Returnera totalsumman.
            foreach (Appliance device in _devices)
            {
                totalEnergy += device.GetDailyEnergyUsage();
            }
            return totalEnergy;
        }
        public void ScheduleAllSchedulableDevices(DateTime time)
        {
            foreach (Appliance device in _devices)
            {
                if (device is ISchedulable dev)
                    dev.Schedule(time);
            }
        }
        public List<ISchedulable> GetSchedulableDevices()
        {
            List<ISchedulable> result = new List<ISchedulable>();
            foreach (Appliance device in _devices)
            {
                // TODO: Lägg till device om den implementerar ISchedulable.
                if (device is ISchedulable dev)
                    result.Add(dev);
            }
            return result;
        }
        public Appliance? FindDeviceByBrand(string brand)
        {
            // TODO: Leta i _devices och returnera första träffen eller null.
            foreach (Appliance device in _devices)
            {
                if(device.Brand == brand) return device;
            }
            return null;
        }


    }

}
