using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Code.Alice
{
    internal class Key
    {
        public bool keyState { get; set; }

        public event EventHandler TurnedOn;
        public event EventHandler TurnedOff;

        public void KeyTurnedOn()
        {
            keyState = true;
            Console.WriteLine("Ключ замкнут");
            TurnedOn();
        }
        public void KeyTurnedOff()
        {

        }

    }
}
