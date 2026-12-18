namespace Models.Systems
{
    public class MuveSystem : IActuator
    {
        public bool IsOn { get; private set; }

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Transport system is turned on.");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Transport system is turned off.");
        }
    }
}
