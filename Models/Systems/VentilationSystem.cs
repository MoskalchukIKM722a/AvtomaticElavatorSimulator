namespace Models.Systems
{
    public class VentilationSystem : IActuator
    {
        public bool IsOn { get; private set; }

        public void TurnOn()
        {
            IsOn = true;
            Console.WriteLine("Ventilation system is turned on.");
        }

        public void TurnOff()
        {
            IsOn = false;
            Console.WriteLine("Ventilation system is turned off.");
        }
        
    }
}
