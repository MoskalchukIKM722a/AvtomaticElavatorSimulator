using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Systems
{
    public interface IActuator
    {
        bool IsOn { get; }
        void TurnOn();
        void TurnOff();
    }
}
