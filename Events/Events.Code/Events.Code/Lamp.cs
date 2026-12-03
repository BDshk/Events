using System;
using System.Collections.Generic;
using System.Text;

namespace Events.Code
{
    // Класс, описывающий лампу в электрической цепи.
    // Лампа имеет номер, состояние (горит/перегорела) и умеет реагировать
    // на замыкание/размыкание ключа, а также сообщать о своей поломке.
    class Lamp
    {
        // Событие, возникающее при перегорании лампы.
        // На него подписывается класс Chain, чтобы обновить состояние цепи.
        public event EventHandler BurnedOut;

        // Порядковый номер лампы (используется для вывода сообщений).
        public int lightNumber { get; set; }

        // Текущее состояние лампы: true — исправна (может гореть),
        // false — перегорела.
        // По умолчанию лампа исправна.
        public bool lightState { get; set; } = true;

        // Конструктор лампы.
        public Lamp(int num)
        { lightNumber = num; }

        // Имитирует перегорание лампы:
        // переводит лампу в неисправное состояние, выводит сообщение
        // и генерирует событие BurnedOut, на которое реагирует цепь.
        public void LampBurnedOut()
        {
            lightState = false;
            Console.WriteLine($"Лампа {lightNumber} перегорела");
            BurnedOut(); // уведомляем подписчиков (Chain) о поломке
        }

        // Реакция лампы на замыкание ключа (включение цепи).
        // Если лампа исправна — выводит сообщение о том, что она загорелась,
        // иначе сообщает, что лампа перегоревшая.
        // Подписывается на событие Chain.PowerOn.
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

        // Реакция лампы на размыкание ключа (выключение цепи).
        // Сообщение выводится только для исправной (горящей) лампы;
        // перегоревшая лампа никак не реагирует.
        // Подписывается на событие Chain.PowerOff.
        public void WhenKeyTurnedOff()
        {
            if (lightState)
            {
                Console.WriteLine($"Лампа {lightNumber} погасла");
            }
        }
    }
}