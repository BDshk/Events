using Events.Code.Alice;
using System;
using System.Collections.Generic;
using System.Text;

namespace Events.Code
{
    public delegate void EventHandler();
    internal class Program
    {
        static void Main() 
        {
            Lamp light1 = new Lamp(1);
            Lamp light2 = new Lamp(2);
            Key key = new Key();
            Console.WriteLine("Программа завершена.");
        }
    }
}