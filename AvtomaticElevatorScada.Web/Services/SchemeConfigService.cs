using Models.Entities;

namespace AvtomaticElevatorScada.Web.Services
{
    public class SchemeConfigService
    {
        private readonly List<SensorView> _sensors = new List<SensorView>
            {
                new SensorView
                {
                    Name = "Пожежа",
                    Topic = "elevator/1/sensors/emergency/fire",
                    X = 345, Y = 205, Max = 1
                },
                new SensorView
                {
                    Name = "Перегрів двигуна",
                    Topic = "elevator/1/sensors/emergency/motor_overheat",
                    X = 345, Y = 285, Max = 1
                },
                new SensorView
                {
                    Name = "Аварійна зупинка",
                    Topic = "elevator/1/sensors/emergency/stop",
                    X = 345, Y = 365, Max = 1
                },
                new SensorView
                {
                    Name = "Температура зовні",
                    Topic = "elevator/1/sensors/outside/temperature",
                    X = 53, Y = 118, Max = 40
                },
                new SensorView
                {
                    Name = "Вологість зовні",
                    Topic = "elevator/1/sensors/outside/humidity",
                    X = 53, Y = 198, Max = 50
                },
                new SensorView
                {
                    Name = "Температура всередині",
                    Topic = "elevator/1/sensors/inside/temperature",
                    X = 1225, Y = 500, Max = 30
                },
                new SensorView
                {
                    Name = "Вологість всередині",
                    Topic = "elevator/1/sensors/inside/humidity",
                    X = 1225, Y = 580, Max = 50
                },
                new SensorView
                {
                    Name = "Рівень заповнення силосу",
                    Topic = "elevator/1/sensors/silos/level",
                    X = 703, Y = 400, Max = 90
                },
                new SensorView
                {
                    Name = "Швидкість норії 1",
                    Topic = "elevator/1/sensors/noriy1/speed",
                    X = 660, Y = 130, Max = 8
                },
                new SensorView
                {
                    Name = "Швидкість норії 2",
                    Topic = "elevator/1/sensors/noriy2/speed",
                    X = 1218, Y = 190, Max = 8
                }
            };

        private readonly List<ActuatorView> _actuators = new List<ActuatorView>
            {
                new ActuatorView
                {
                    Name = "Транспортна система",
                    Topic = "elevator/1/actuators/transport/state",
                    Kind = "transport",
                    X = 935, Y = 45
                },
                new ActuatorView
                {
                    Name = "Живлення",
                    Topic = "elevator/1/actuators/power/state",
                    Kind = "power",
                    X = 170, Y = 790
                },
                new ActuatorView
                {
                    Name = "Вентиляція",
                    Topic = "elevator/1/actuators/ventilation/state",
                    Kind = "fan",
                    X = 1310, Y = 370
                }
            };
        public bool UpdateMax(string topic, int max)
        {
            foreach (SensorView sensor in _sensors)
            {
                if (sensor.Topic == topic)
                {
                    sensor.Max = max;
                    return true;
                }
            }
            return false;
        }

        public IReadOnlyList<SensorView> GetSensors()
        {
            return _sensors;
        }

        public IReadOnlyList<ActuatorView> GetActuators()
        {
            return _actuators;
        }
    }
}
