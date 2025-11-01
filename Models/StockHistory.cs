using SQLite;

namespace maui.Models
{
    [Table("StockHistory")]
    public class StockHistory
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Symbol { get; set; }

        public DateTime Date { get; set; }

        public double OpenPrice { get; set; }

        public double HighPrice { get; set; }

        public double LowPrice { get; set; }

        public double ClosePrice { get; set; }

        public long Volume { get; set; }

        public DateTime CachedDate { get; set; }
    }
}
