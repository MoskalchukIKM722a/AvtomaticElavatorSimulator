using Models.Entities;
using System.Collections.Concurrent;

namespace AvtomaticElevatorScada.Web.Services
{
    public class ActuatorStateCache
    {
        private readonly ConcurrentDictionary<string, ActuatorState> _mqtt = new();
        private readonly ConcurrentDictionary<string, ActuatorState> _manual = new();

        public void Update(ActuatorState state)
        {
            _mqtt[state.Topic] = state;
        }

        public void SetManual(string topic, bool isOn)
        {
            _manual[topic] = new ActuatorState
            {
                Topic = topic,
                IsOn = isOn,
                IsManual = true,
                Reason = "ручне керування",
                ChangedAtUtc = DateTimeOffset.UtcNow
            };
        }

        public void SetAuto(string topic)
        {
            _manual.TryRemove(topic, out _);
        }

        public List<ActuatorState> GetAll()
        {
            List<ActuatorState> result = new();

            foreach (string topic in _mqtt.Keys.Union(_manual.Keys))
            {
                if (_manual.TryGetValue(topic, out ActuatorState? manual))
                {
                    result.Add(manual);
                }
                else if (_mqtt.TryGetValue(topic, out ActuatorState? state))
                {
                    result.Add(state);
                }
            }

            return result;
        }
    }
}
