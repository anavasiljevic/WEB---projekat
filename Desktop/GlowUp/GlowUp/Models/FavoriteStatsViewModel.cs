namespace GlowUp.Models
{
    public class FavoriteStatsViewModel
    {
        public List<FavoriteProductRow> TopProducts { get; set; } = new();
        public List<FavoriteEntryRow> Entries { get; set; } = new();
    }

    public class FavoriteProductRow
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Category { get; set; } = "";
        public int Count { get; set; }
    }

    public class FavoriteEntryRow
    {
        public string ProductName { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public DateTime CreatedAtUtc { get; set; }
    }
}
