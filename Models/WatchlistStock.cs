using SQLite;

namespace maui.Models
{
    [Table("WatchlistStocks")]
    public class WatchlistStock
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Symbol { get; set; }

        public string CompanyName { get; set; }

        public DateTime AddedDate { get; set; }

        public double? PriceAlert { get; set; }

        public double CurrentPrice { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
