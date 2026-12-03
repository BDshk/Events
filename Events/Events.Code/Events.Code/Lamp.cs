using System;
using System.Collections.Generic;
using System.Text;

namespace Events.Code
{
    internal class Lamp
    {
        public event EventHandler BurnedOut;
        public int lightNumber { get; set; }
        public bool lightState { get; set; } = true;
        public Lamp(int num)
        { lightNumber = num; }
        public void LampBurnedOut()
        {
        }

        public void WhenKeyTurnedOn()
        {
        }
        public void WhenKeyTurnedOff()
        {
        }
    }
}
