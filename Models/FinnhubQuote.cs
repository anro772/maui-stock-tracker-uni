using System.Text.Json.Serialization;

namespace maui.Models
{
    public class FinnhubQuote
    {
        [JsonPropertyName("c")]
        public double CurrentPrice { get; set; }

        [JsonPropertyName("d")]
        public double Change { get; set; }

        [JsonPropertyName("dp")]
        public double PercentChange { get; set; }

        [JsonPropertyName("h")]
        public double HighPrice { get; set; }

        [JsonPropertyName("l")]
        public double LowPrice { get; set; }

        [JsonPropertyName("o")]
        public double OpenPrice { get; set; }

        [JsonPropertyName("pc")]
        public double PreviousClose { get; set; }

        [JsonPropertyName("t")]
        public long Timestamp { get; set; }
    }
}
