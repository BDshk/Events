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
            lightState = false;
            Console.WriteLine($"Лампа {lightNumber} перегорела");
            BurnedOut();
        }

        public void WhenKeyTurnedOn()
        {
            if (lightState)
            {
                Console.WriteLine($"Лампа {lightNumber} загорелась");
            }
            else
            {
                Console.WriteLine($"Лампа {lightNumber} перегоревшая");
            }
        }
        public void WhenKeyTurnedOff()
        {
            if (lightState)
            {
                Console.WriteLine($"Лампа {lightNumber} погасла");
            }
        }
    }
}
