using maui.Services;
using maui.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace maui.Views;

[QueryProperty(nameof(Symbol), "symbol")]
public partial class StockDetailPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private readonly DatabaseService _databaseService;
    private string _symbol;
    private ObservableCollection<ISeries> _series;

    public string Symbol
    {
        get => _symbol;
        set
        {
            _symbol = value;
            OnPropertyChanged();
            _ = LoadStockDataAsync();
        }
    }

    public StockDetailPage()
    {
        InitializeComponent();
        _finnhubService = App.ServiceProvider.GetService<FinnhubService>();
        _databaseService = App.ServiceProvider.GetService<DatabaseService>();

        TimeRangePicker.SelectedIndex = 2; // Default to 1 Month
        _series = new ObservableCollection<ISeries>();
    }

    private async Task LoadStockDataAsync()
    {
        if (string.IsNullOrEmpty(_symbol))
            return;

        try
        {
            SymbolLabel.Text = _symbol;

            // Load current quote
            var quote = await _finnhubService.GetQuoteAsync(_symbol);
            if (quote != null)
            {
                PriceLabel.Text = $"${quote.CurrentPrice:F2}";
                ChangeLabel.Text = $"{quote.PercentChange:F2}%";
                ChangeLabel.TextColor = quote.PercentChange >= 0 ? Colors.Green : Colors.Red;

                OpenLabel.Text = $"${quote.OpenPrice:F2}";
                HighLabel.Text = $"${quote.HighPrice:F2}";
                LowLabel.Text = $"${quote.LowPrice:F2}";
                PrevCloseLabel.Text = $"${quote.PreviousClose:F2}";
            }

            // Load company profile
            var profile = await _finnhubService.GetCompanyProfileAsync(_symbol);
            if (profile != null)
            {
                CompanyNameLabel.Text = profile.Name ?? _symbol;
            }

            // Load chart data
            await LoadChartDataAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load stock data: {ex.Message}", "OK");
        }
    }

    private async Task LoadChartDataAsync()
    {
        try
        {
            var (from, to, resolution) = GetTimeRangeParameters();

            var candleData = await _finnhubService.GetCandleDataAsync(_symbol, resolution, from, to);

            if (candleData != null && candleData.Close != null && candleData.Close.Count > 0)
            {
                // Create line series for price chart
                var values = new List<double>();
                for (int i = 0; i < candleData.Close.Count; i++)
                {
                    values.Add(candleData.Close[i]);
                }

                _series.Clear();
                _series.Add(new LineSeries<double>
                {
                    Values = values,
                    Fill = null,
                    GeometrySize = 0,
                    LineSmoothness = 0.5,
                    Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 2 }
                });

                PriceChart.Series = _series;
            }
            else
            {
                // Show user-friendly message if no data
                System.Diagnostics.Debug.WriteLine($"No chart data available. Status: {candleData?.Status}");
                await DisplayAlert("Chart Data", "No historical data available for this time range. Try a different time period.", "OK");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load chart: {ex.Message}");
            await DisplayAlert("Error", $"Failed to load chart data: {ex.Message}", "OK");
        }
    }

    private (long from, long to, string resolution) GetTimeRangeParameters()
    {
        var to = DateTimeOffset.Now.ToUnixTimeSeconds();
        long from;
        string resolution;

        switch (TimeRangePicker.SelectedIndex)
        {
            case 0: // 1 Day
                from = DateTimeOffset.Now.AddDays(-1).ToUnixTimeSeconds();
                resolution = "5";
                break;
            case 1: // 1 Week
                from = DateTimeOffset.Now.AddDays(-7).ToUnixTimeSeconds();
                resolution = "15";
                break;
            case 2: // 1 Month
                from = DateTimeOffset.Now.AddMonths(-1).ToUnixTimeSeconds();
                resolution = "60";
                break;
            case 3: // 1 Year
                from = DateTimeOffset.Now.AddYears(-1).ToUnixTimeSeconds();
                resolution = "D";
                break;
            case 4: // 5 Years
                from = DateTimeOffset.Now.AddYears(-5).ToUnixTimeSeconds();
                resolution = "W";
                break;
            default:
                from = DateTimeOffset.Now.AddMonths(-1).ToUnixTimeSeconds();
                resolution = "60";
                break;
        }

        return (from, to, resolution);
    }

    private async void OnTimeRangeChanged(object sender, EventArgs e)
    {
        await LoadChartDataAsync();
    }

    private async void OnAddToWatchlistClicked(object sender, EventArgs e)
    {
        try
        {
            var existingStock = await _databaseService.GetWatchlistStockAsync(_symbol);
            if (existingStock != null)
            {
                await DisplayAlert("Info", $"{_symbol} is already in your watchlist", "OK");
                return;
            }

            var quote = await _finnhubService.GetQuoteAsync(_symbol);
            var watchlistStock = new WatchlistStock
            {
                Symbol = _symbol,
                CompanyName = CompanyNameLabel.Text,
                CurrentPrice = quote?.CurrentPrice ?? 0,
                AddedDate = DateTime.Now,
                LastUpdated = DateTime.Now
            };

            await _databaseService.AddToWatchlistAsync(watchlistStock);
            await DisplayAlert("Success", $"{_symbol} added to watchlist", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to add to watchlist: {ex.Message}", "OK");
        }
    }
}
