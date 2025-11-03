using System.Text.Json.Serialization;

namespace maui.Models
{
    public class TwelveDataTimeSeries
    {
        [JsonPropertyName("meta")]
        public TwelveDataMeta Meta { get; set; }

        [JsonPropertyName("values")]
        public List<TwelveDataValue> Values { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }

    public class TwelveDataMeta
    {
        [JsonPropertyName("symbol")]
        public string Symbol { get; set; }

        [JsonPropertyName("interval")]
        public string Interval { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("exchange_timezone")]
        public string ExchangeTimezone { get; set; }

        [JsonPropertyName("exchange")]
        public string Exchange { get; set; }

        [JsonPropertyName("mic_code")]
        public string MicCode { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }
    }

    public class TwelveDataValue
    {
        [JsonPropertyName("datetime")]
        public string Datetime { get; set; }

        [JsonPropertyName("open")]
        public string Open { get; set; }

        [JsonPropertyName("high")]
        public string High { get; set; }

        [JsonPropertyName("low")]
        public string Low { get; set; }

        [JsonPropertyName("close")]
        public string Close { get; set; }

        [JsonPropertyName("volume")]
        public string Volume { get; set; }
    }
}
