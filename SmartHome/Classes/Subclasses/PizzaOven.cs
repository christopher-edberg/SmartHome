namespace SmartHome.Classes.Subclasses
{
    public class PizzaOven : Oven
    {
        public PizzaOven(string brand, string room, int maxTemperature)
        : base(brand, room, maxTemperature)
        {
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()} PizzaOven.";
        }
    }

}
