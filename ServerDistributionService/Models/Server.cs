namespace ServerDistributionService.Models
{
    public class Server
    {
        public int ID { get; set; }
        public string OSName { get; set; } = string.Empty;
        public int MemoryVolume { get; set; }
        public int DiscVolume { get; set; }
        public int CoreAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
