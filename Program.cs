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
        }
    }
}

