using System.Text.Json;
using maui.Models;
using maui.Helpers;

namespace maui.Services
{
    public class FinnhubService
    {
        private readonly HttpClient _httpClient;
        private const int RateLimitDelay = 1000; // 1 second between calls to respect rate limits
        private DateTime _lastCallTime = DateTime.MinValue;

        public FinnhubService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(Constants.FinnhubBaseUrl)
            };
        }

        private async Task RateLimitAsync()
        {
            var timeSinceLastCall = DateTime.Now - _lastCallTime;
            if (timeSinceLastCall.TotalMilliseconds < RateLimitDelay)
            {
                await Task.Delay(RateLimitDelay - (int)timeSinceLastCall.TotalMilliseconds);
            }
            _lastCallTime = DateTime.Now;
        }

        public async Task<FinnhubQuote> GetQuoteAsync(string symbol)
        {
            try
            {
                await RateLimitAsync();
                var response = await _httpClient.GetAsync($"quote?symbol={symbol}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<FinnhubQuote>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching quote: {ex.Message}");
                return null;
            }
        }

        public async Task<FinnhubCandle> GetCandleDataAsync(string symbol, string resolution, long from, long to)
        {
            try
            {
                await RateLimitAsync();
                var response = await _httpClient.GetAsync(
                    $"stock/candle?symbol={symbol}&resolution={resolution}&from={from}&to={to}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<FinnhubCandle>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching candle data: {ex.Message}");
                return null;
            }
        }

        public async Task<List<FinnhubNews>> GetMarketNewsAsync(string category = "general")
        {
            try
            {
                await RateLimitAsync();
                var response = await _httpClient.GetAsync($"news?category={category}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return new List<FinnhubNews>();
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<FinnhubNews>>(json) ?? new List<FinnhubNews>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching news: {ex.Message}");
                return new List<FinnhubNews>();
            }
        }

        public async Task<List<FinnhubNews>> GetCompanyNewsAsync(string symbol, DateTime from, DateTime to)
        {
            try
            {
                await RateLimitAsync();
                var fromStr = from.ToString("yyyy-MM-dd");
                var toStr = to.ToString("yyyy-MM-dd");
                var response = await _httpClient.GetAsync(
                    $"company-news?symbol={symbol}&from={fromStr}&to={toStr}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return new List<FinnhubNews>();
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<FinnhubNews>>(json) ?? new List<FinnhubNews>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching company news: {ex.Message}");
                return new List<FinnhubNews>();
            }
        }

        public async Task<FinnhubSearchResult> SearchSymbolAsync(string query)
        {
            try
            {
                await RateLimitAsync();
                var response = await _httpClient.GetAsync($"search?q={query}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return new FinnhubSearchResult { Count = 0, Result = new List<FinnhubSymbol>() };
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<FinnhubSearchResult>(json) ??
                       new FinnhubSearchResult { Count = 0, Result = new List<FinnhubSymbol>() };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching symbols: {ex.Message}");
                return new FinnhubSearchResult { Count = 0, Result = new List<FinnhubSymbol>() };
            }
        }

        public async Task<FinnhubCompanyProfile> GetCompanyProfileAsync(string symbol)
        {
            try
            {
                await RateLimitAsync();
                var response = await _httpClient.GetAsync($"stock/profile2?symbol={symbol}&token={Constants.FinnhubApiKey}");

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<FinnhubCompanyProfile>(json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching company profile: {ex.Message}");
                return null;
            }
        }
    }
}
