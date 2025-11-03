using maui.Services;
using maui.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using LiveChartsCore.Defaults;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace maui.Views;

[QueryProperty(nameof(Symbol), "symbol")]
public partial class StockDetailPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private readonly DatabaseService _databaseService;
    private string _symbol;
    private FinnhubQuote _currentQuote;
    private ObservableCollection<ISeries> _series;
    private CancellationTokenSource _cancellationTokenSource;
    private bool _isInitialPageLoad = true;
    private bool _isDisposing = false;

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
        _cancellationTokenSource = new CancellationTokenSource();

        var labelColor = Application.Current.RequestedTheme == AppTheme.Dark
            ? SKColors.White
            : SKColors.Black;
        var labelPaint = new SolidColorPaint(labelColor);
        var separatorPaint = new SolidColorPaint(labelColor.WithAlpha(100)) { StrokeThickness = 0.5f };

        PriceChart.XAxes = new Axis[]
        {
            new Axis
            {
                Labeler = value => new DateTime((long)value).ToString("g"),
                LabelsRotation = 15,
                TextSize = 10,
                UnitWidth = TimeSpan.FromDays(1).Ticks,
                LabelsPaint = labelPaint,
                SeparatorsPaint = separatorPaint
            }
        };

        PriceChart.YAxes = new Axis[]
        {
            new Axis
            {
                Labeler = value => value.ToString("C"),
                TextSize = 10,
                LabelsPaint = labelPaint,
                SeparatorsPaint = separatorPaint
            }
        };

        PriceChart.Series = _series;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _isDisposing = false; // Reset flag when page appears
    }

    private void ResetCancellationToken()
    {
        try
        {
            _cancellationTokenSource?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // Already disposed, ignore
        }

        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = new CancellationTokenSource();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Mark as disposing to prevent any further updates
        _isDisposing = true;

        // Cancel any pending operations and clean up
        try
        {
            _cancellationTokenSource?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // Already disposed, ignore
        }

        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = null;

        // Clear chart bindings to prevent updates after disposal
        try
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    if (PriceChart != null)
                    {
                        PriceChart.Series = null;
                        PriceChart.XAxes = null;
                        PriceChart.YAxes = null;
                    }
                    _series?.Clear();
                }
                catch (Exception innerEx)
                {
                    Debug.WriteLine($"[DISPOSE] Error in MainThread action: {innerEx.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DISPOSE] Error clearing chart: {ex.Message}");
        }
    }

    private async Task LoadStockDataAsync()
    {
        if (string.IsNullOrEmpty(_symbol))
            return;

        _isInitialPageLoad = true;
        ResetCancellationToken();
        var token = _cancellationTokenSource.Token;

        try
        {
            if (token.IsCancellationRequested) return;

            SymbolLabel.Text = _symbol;
            _currentQuote = await _finnhubService.GetQuoteAsync(_symbol);

            if (token.IsCancellationRequested) return;

            if (_currentQuote != null)
            {
                PriceLabel.Text = $"${_currentQuote.CurrentPrice:F2}";
                ChangeLabel.Text = $"{_currentQuote.PercentChange:F2}%";
                ChangeLabel.TextColor = _currentQuote.PercentChange >= 0 ? Colors.Green : Colors.Red;
                OpenLabel.Text = $"${_currentQuote.OpenPrice:F2}";
                HighLabel.Text = $"${_currentQuote.HighPrice:F2}";
                LowLabel.Text = $"${_currentQuote.LowPrice:F2}";
                PrevCloseLabel.Text = $"${_currentQuote.PreviousClose:F2}";
            }

            var profile = await _finnhubService.GetCompanyProfileAsync(_symbol);

            if (token.IsCancellationRequested) return;

            if (profile != null)
            {
                CompanyNameLabel.Text = profile.Name ?? _symbol;
            }

            await LoadChartDataAsync(token);

            _isInitialPageLoad = false;
        }
        catch (Exception ex)
        {
            if (!token.IsCancellationRequested)
                await DisplayAlert("Error", $"Failed to load stock data: {ex.Message}", "OK");
        }
    }

    private async Task LoadChartDataAsync(CancellationToken token)
    {
        try
        {
            if (token.IsCancellationRequested) return;

            var (from, to, resolution) = GetTimeRangeParameters();
            var candleData = await _finnhubService.GetCandleDataAsync(_symbol, resolution, from, to);

            if (token.IsCancellationRequested) return;

            List<DateTimePoint> values;

            // Try Finnhub data first
            if (candleData != null && candleData.Timestamps != null &&
                candleData.High != null && candleData.Low != null &&
                candleData.Timestamps.Count > 0 &&
                candleData.Timestamps.Count == candleData.High.Count &&
                candleData.Timestamps.Count == candleData.Low.Count)
            {
                Debug.WriteLine("[CHART] Using Finnhub data");
                values = new List<DateTimePoint>();
                for (int i = 0; i < candleData.Timestamps.Count; i++)
                {
                    var midPrice = (candleData.High[i] + candleData.Low[i]) / 2;

                    values.Add(new DateTimePoint(
                        DateTimeOffset.FromUnixTimeSeconds(candleData.Timestamps[i]).LocalDateTime,
                        midPrice
                    ));
                }

                if (_currentQuote != null && candleData.Timestamps.Any() && _currentQuote.Timestamp > candleData.Timestamps.Last())
                {
                    values.Add(new DateTimePoint(
                        DateTimeOffset.FromUnixTimeSeconds(_currentQuote.Timestamp).LocalDateTime,
                        _currentQuote.CurrentPrice));
                }
            }
            else
            {
                // Finnhub failed, try Twelve Data API (real historical data)
                Debug.WriteLine("[CHART] Finnhub unavailable, trying Twelve Data API");

                // Convert Unix timestamps to DateTime for Twelve Data API
                var startDate = DateTimeOffset.FromUnixTimeSeconds(from).DateTime;
                var endDate = DateTimeOffset.FromUnixTimeSeconds(to).DateTime;

                // Determine interval based on time range
                string interval = TimeRangePicker.SelectedIndex switch
                {
                    0 => "5min",   // 1 Day - 5 minute intervals
                    1 => "1h",     // 1 Week - hourly intervals
                    2 => "1day",   // 1 Month - daily intervals
                    3 => "1day",   // 1 Year - daily intervals
                    4 => "1week",  // 5 Years - weekly intervals
                    _ => "1day"
                };

                var twelveData = await _finnhubService.GetTimeSeriesFromTwelveDataAsync(_symbol, startDate, endDate, interval);

                if (token.IsCancellationRequested) return;

                if (twelveData?.Values != null && twelveData.Values.Count > 0)
                {
                    Debug.WriteLine($"[CHART] Using Twelve Data (real data): {twelveData.Values.Count} points from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}");
                    values = new List<DateTimePoint>();

                    // Twelve Data returns newest first, so reverse it
                    var sortedValues = twelveData.Values.OrderBy(v => DateTime.Parse(v.Datetime)).ToList();

                    foreach (var value in sortedValues)
                    {
                        if (DateTime.TryParse(value.Datetime, out var dateTime) &&
                            double.TryParse(value.Close, out var closePrice))
                        {
                            values.Add(new DateTimePoint(dateTime, closePrice));
                        }
                    }
                }
                else
                {
                    // Both APIs failed, use demo data
                    Debug.WriteLine("[CHART] Both APIs failed, using demo data");
                    values = GenerateDemoChartData();
                }
            }

            if (!token.IsCancellationRequested && !_isDisposing && _series != null)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    try
                    {
                        if (!_isDisposing && _series != null)
                        {
                            _series.Clear();
                            _series.Add(new LineSeries<DateTimePoint>
                            {
                                Values = values,
                                Fill = null,
                                GeometrySize = 0,
                                LineSmoothness = 0.5,
                                Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 2 },
                                TooltipLabelFormatter = (point) => $"{point.Model.DateTime:g}: {point.PrimaryValue:C2}"
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[CHART] Error updating series: {ex.Message}");
                    }
                });
            }
        }
        catch (OperationCanceledException)
        {
            Debug.WriteLine("[CHART] Load cancelled - page navigating away");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[CHART] Failed to load chart: {ex.Message}");
            if (!token.IsCancellationRequested && !_isDisposing && _series != null)
            {
                try
                {
                    var demoValues = GenerateDemoChartData();
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        try
                        {
                            if (!_isDisposing && _series != null)
                            {
                                _series.Clear();
                                _series.Add(new LineSeries<DateTimePoint>
                                {
                                    Values = demoValues,
                                    Fill = null,
                                    GeometrySize = 0,
                                    LineSmoothness = 0.5,
                                    Stroke = new SolidColorPaint(SKColors.DodgerBlue) { StrokeThickness = 2 },
                                    TooltipLabelFormatter = (point) => $"{point.Model.DateTime:g}: {point.PrimaryValue:C2}"
                                });
                            }
                        }
                        catch (Exception innerEx)
                        {
                            Debug.WriteLine($"[CHART] Error in fallback UI update: {innerEx.Message}");
                        }
                    });
                }
                catch (Exception fallbackEx)
                {
                    Debug.WriteLine($"[CHART] Failed to set fallback chart: {fallbackEx.Message}");
                }
            }
        }
    }

    private List<DateTimePoint> GenerateDemoChartData()
    {
        var random = new Random();
        var basePrice = _currentQuote?.CurrentPrice > 0 ? _currentQuote.CurrentPrice : 250.0;
        var values = new List<DateTimePoint>();

        var (from, to, resolution) = GetTimeRangeParameters();
        var startDate = DateTimeOffset.FromUnixTimeSeconds(from).LocalDateTime;
        var endDate = DateTimeOffset.FromUnixTimeSeconds(to).LocalDateTime;

        var timeStep = (endDate - startDate) / 30;
        var minPrice = basePrice * 0.8;
        var maxPrice = basePrice * 1.2;

        for (int i = 0; i < 30; i++)
        {
            var change = (random.NextDouble() - 0.5) * (basePrice * 0.05);
            basePrice += change;
            values.Add(new DateTimePoint(
                startDate.Add(timeStep * i),
                Math.Max(minPrice, Math.Min(maxPrice, basePrice))
            ));
        }

        return values;
    }

    // **THIS IS THE UPDATED METHOD**
    private (long from, long to, string resolution) GetTimeRangeParameters()
    {
        var to = DateTimeOffset.Now.ToUnixTimeSeconds();
        long from;
        string resolution;

        switch (TimeRangePicker.SelectedIndex)
        {
            case 0: // 1 Day
                from = DateTimeOffset.Now.AddDays(-1).ToUnixTimeSeconds();
                resolution = "5"; // 5-minute intervals
                break;
            case 1: // 1 Week
                from = DateTimeOffset.Now.AddDays(-7).ToUnixTimeSeconds();
                resolution = "60"; // CHANGED: Hourly intervals (was "15")
                break;
            case 2: // 1 Month
                from = DateTimeOffset.Now.AddMonths(-1).ToUnixTimeSeconds();
                resolution = "D";  // CHANGED: Daily intervals (was "60")
                break;
            case 3: // 1 Year
                from = DateTimeOffset.Now.AddYears(-1).ToUnixTimeSeconds();
                resolution = "W";  // CHANGED: Weekly intervals (was "D")
                break;
            case 4: // 5 Years
                from = DateTimeOffset.Now.AddYears(-5).ToUnixTimeSeconds();
                resolution = "W";  // Weekly intervals
                break;
            default:
                from = DateTimeOffset.Now.AddMonths(-1).ToUnixTimeSeconds();
                resolution = "D";  // CHANGED: Daily intervals (was "60")
                break;
        }

        return (from, to, resolution);
    }

    private async void OnTimeRangeChanged(object sender, EventArgs e)
    {
        if (_isInitialPageLoad || _cancellationTokenSource == null)
            return;

        try
        {
            ResetCancellationToken();
            if (_cancellationTokenSource != null)
            {
                await LoadChartDataAsync(_cancellationTokenSource.Token);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[CHART] Error in OnTimeRangeChanged: {ex.Message}");
        }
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

            var quote = _currentQuote ?? await _finnhubService.GetQuoteAsync(_symbol);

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