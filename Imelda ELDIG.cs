using System;
using System.Threading;

namespace OverheatFSM_CSharp
{
    enum SystemState { IDLE = 0, COOLING = 1, CRITICAL = 2, SHUTDOWN = 3 }

    class OverheatController
    {
        private SystemState currentState = SystemState.IDLE;
        public SystemState CurrentState => currentState;

        public bool Fan60Percent => currentState == SystemState.COOLING;
        public bool Fan100Percent => currentState == SystemState.CRITICAL || currentState == SystemState.SHUTDOWN;
        public bool BuzzerOn => currentState == SystemState.CRITICAL || currentState == SystemState.SHUTDOWN;
        public bool RelayOn => currentState != SystemState.SHUTDOWN;
        public bool LedRed => currentState == SystemState.CRITICAL || currentState == SystemState.SHUTDOWN;
        public bool LedYellow => currentState == SystemState.COOLING;
        public bool LedGreen => currentState == SystemState.IDLE;

        public void UpdateState(float temperature)
        {
            bool A = temperature >= 50.0f;
            bool B = temperature >= 70.0f;

            switch (currentState)
            {
                case SystemState.IDLE:
                    if (A) currentState = SystemState.COOLING;
                    break;
                case SystemState.COOLING:
                    if (B) currentState = SystemState.CRITICAL;
                    else if (temperature < 48.0f) currentState = SystemState.IDLE;
                    break;
                case SystemState.CRITICAL:
                    if (temperature >= 90.0f) currentState = SystemState.SHUTDOWN;
                    else if (temperature < 68.0f) currentState = SystemState.COOLING;
                    break;
                case SystemState.SHUTDOWN:
                    // stay shutdown until manual reset (not implemented in console auto)
                    break;
            }
        }

        public void PrintStatus(float temp)
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("==========================================");
            Console.WriteLine(" SISTEM DETEKSI OVERHEAT – FSM C# VERSION");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Suhu Saat Ini     : {temp:00.0} °C");
            Console.WriteLine($"State FSM         : {currentState} ({Convert.ToString((int)currentState, 2).PadLeft(2, '0')})");
            Console.WriteLine();
            Console.WriteLine($"Kipas             : {(Fan100Percent ? "100%" : (Fan60Percent ? "60%" : "OFF"))}");
            Console.WriteLine($"Buzzer            : {(BuzzerOn ? "ON " : "OFF")}");
            Console.WriteLine($"Relay Mesin       : {(RelayOn ? "ON " : "OFF – SHUTDOWN!")}");
            Console.WriteLine($"LED Merah         : {(LedRed ? "ON " : "OFF")}");
            Console.WriteLine($"LED Kuning        : {(LedYellow ? "ON " : "OFF")}");
            Console.WriteLine($"LED Hijau         : {(LedGreen ? "ON " : "OFF")}");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Tekan Ctrl+C untuk keluar.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var fsm = new OverheatController();
            float suhu = 30.0f;
            var rand = new Random();

            while (true)
            {
                // random-walk style: naik atau turun sedikit, dengan peluang lonjakan
                float delta = (float)(rand.NextDouble() * 2.0 - 1.0); // -1..+1
                if (rand.NextDouble() < 0.12) delta += (float)(rand.NextDouble() * 6.0); // occasional spike up
                if (rand.NextDouble() < 0.05) delta -= (float)(rand.NextDouble() * 4.0); // occasional drop

                suhu += delta;
                if (suhu < 0) suhu = 0;
                if (suhu > 120) suhu = 120;

                fsm.UpdateState(suhu);
                fsm.PrintStatus(suhu);

                Thread.Sleep(500);
            }
        }
    }
}
