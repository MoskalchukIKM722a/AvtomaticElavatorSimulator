namespace Models.Systems
{
    public class PowerSystems : IActuator
    {
        public bool IsOn { get; private set; }

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Power is turned on.");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Power is turned off.");
        }

    }
}
