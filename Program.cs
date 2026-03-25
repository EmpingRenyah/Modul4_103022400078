namespace MyApp
{
    public class KodePaket
    {
        public readonly Dictionary<string, string> TABLE = new Dictionary<string, string>
        {
            { "Basic", "P201" },
            { "Standard", "P202" },
            { "Premium", "P203" },
            { "Unlimited", "P204" },
            { "Gaming", "P205" },
            { "Streaming", "P206}" },
            { "Family", "P207" },
            { "Business", "P208" },
            { "Student", "P209" },
            { "Traveler", " P210" }
        };

        public string GetKodePaket(string paketName)
        {
            if (TABLE.TryGetValue(paketName, out var kode))
            {
                return kode;
            }
            else
            {
                throw new ArgumentException($"Paket name '{paketName}' not found in the table.");
            }
        }

        public static void Main(string[] args)
        {
            try
            {
                string paketName = "Premium";
                string kodePaket = new KodePaket().GetKodePaket(paketName);
                Console.WriteLine($"Kode paket for '{paketName}' is: {kodePaket}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            MesinKopi mesinKopi = new MesinKopi();
        }
    }

    public class MesinKopi
    {
        enum State
        {
            OFF,
            STANDBY,
            BREWING,
            MAINTENANCE
        }
        public MesinKopi()
        {
            State state = State.OFF;
            string[] screenName =
                { "OFF", "STANDBY", "BREWING", "MAINTENANCE" };

            while (true)
            {
                Console.WriteLine($"Current state: {screenName[(int)state]}");
                Console.WriteLine("Enter command (power_on, power_off, start_brew, finish_brew, start_maintenance, finish_maintenance):");
                string command = Console.ReadLine();

                switch (command.ToLower())
                {
                    case "power_on":
                        if (state == State.OFF)
                        {
                            state = State.STANDBY;
                            Console.WriteLine("Mesin Off berubah menjadi Standby");
                        }
                        else
                        {
                            Console.WriteLine("Mesin sudah menyala");
                        }
                        break;
                    case "power_off":
                        if (state == State.STANDBY)
                        {
                            state = State.OFF;
                            Console.WriteLine("Mesin Standby berubah menjadi Off");
                        }
                        else if (state == State.BREWING)
                        {
                            Console.WriteLine("Tidak bisa mematikan mesin saat sedang brewing.");
                        }
                        else if (state == State.MAINTENANCE)
                        {
                            Console.WriteLine("Tidak bisa mematikan mesin saat sedang maintenance.");
                        }
                        else
                        {
                            Console.WriteLine("Mesin sudah mati");
                        }
                        break;
                    case "start_brew":
                        if (state == State.STANDBY)
                        {
                            state = State.BREWING;
                            Console.WriteLine("Mesin Standby berubah menjadi Brewing");
                        }
                        else if (state == State.OFF)
                        {
                            Console.WriteLine("Tidak bisa memulai brewing saat mesin mati.");
                        }
                        else if (state == State.MAINTENANCE)
                        {
                            Console.WriteLine("Tidak bisa memulai brewing saat mesin sedang maintenance.");
                        }
                        else
                        {
                            Console.WriteLine("Mesin sedang brewing.");
                        }
                        break;
                    case "finish_brew":
                        if (state == State.BREWING)
                        {
                            state = State.STANDBY;
                            Console.WriteLine("Mesin Brewing berubah menjadi Standby");
                        }
                        else
                        {
                            Console.WriteLine("Mesin tidak sedang brewing.");
                        }
                        break;
                    case "start_maintenance":
                        if (state == State.STANDBY)
                        {
                            state = State.MAINTENANCE;
                            Console.WriteLine("Mesin Standby berubah menjadi Maintenance");
                        }
                        else if (state == State.OFF)
                        {
                            Console.WriteLine("Tidak bisa memulai maintenance saat mesin mati.");

                        }
                        else if (state == State.BREWING)
                        {
                            Console.WriteLine("Tidak bisa memulai maintenance saat mesin sedang brewing.");
                        }
                        else
                        {
                            Console.WriteLine("Mesin sedang maintenance.");
                        }
                        break;
                    case "finish_maintenance":
                        if (state == State.MAINTENANCE)
                        {
                            state = State.STANDBY;
                            Console.WriteLine("Mesin Maintenance berubah menjadi Standby");
                        }
                        else
                        {
                            Console.WriteLine("Mesin tidak sedang maintenance.");
                        }
                        break;
                    default:
                        Console.WriteLine("Perubahan state tidak valid");
                        break;
                }
            }
        }
    }
}

