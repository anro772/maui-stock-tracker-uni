using maui.Services;
using maui.Helpers;
using System.Collections.ObjectModel;

namespace maui.Views;

public partial class DashboardPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private ObservableCollection<MarketIndex> _indices;
    private ObservableCollection<PopularStock> _popularStocks;

    public DashboardPage()
    {
        InitializeComponent();
        _finnhubService = App.ServiceProvider.GetService<FinnhubService>();

        _indices = new ObservableCollection<MarketIndex>();
        _popularStocks = new ObservableCollection<PopularStock>();

        IndicesCollection.ItemsSource = _indices;
        PopularStocksList.ItemsSource = _popularStocks;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDataAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            LoadingIndicator.IsRunning = true;
            LoadingIndicator.IsVisible = true;

            // Load market indices (simulated - Finnhub free tier doesn't have indices)
            _indices.Clear();
            _indices.Add(new MarketIndex { Symbol = "S&P 500", Name = "S&P 500", Price = 4500.50, Change = 0.75 });
            _indices.Add(new MarketIndex { Symbol = "NASDAQ", Name = "NASDAQ", Price = 14200.30, Change = 1.20 });
            _indices.Add(new MarketIndex { Symbol = "DOW JONES", Name = "DOW JONES", Price = 35800.25, Change = -0.30 });

            // Load popular stocks
            _popularStocks.Clear();
            var popularSymbols = new[] { "AAPL", "MSFT", "GOOGL", "AMZN", "TSLA" };

            foreach (var symbol in popularSymbols)
            {
                var quote = await _finnhubService.GetQuoteAsync(symbol);
                if (quote != null)
                {
                    _popularStocks.Add(new PopularStock
                    {
                        Symbol = symbol,
                        CompanyName = GetCompanyName(symbol),
                        Price = quote.CurrentPrice,
                        Change = quote.PercentChange,
                        AvatarSource = StockAvatarHelper.GenerateAvatar(symbol, 40)
                    });
                }
            }

            LastUpdateLabel.Text = $"Last updated: {DateTime.Now:HH:mm:ss}";
            MarketStatusLabel.Text = "Market Data Loaded";
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private string GetCompanyName(string symbol)
    {
        return symbol switch
        {
            "AAPL" => "Apple Inc.",
            "MSFT" => "Microsoft Corp.",
            "GOOGL" => "Alphabet Inc.",
            "AMZN" => "Amazon.com Inc.",
            "TSLA" => "Tesla Inc.",
            _ => symbol
        };
    }

    private async void OnStockTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is PopularStock stock)
        {
            await Shell.Current.GoToAsync($"stockdetail?symbol={stock.Symbol}");
        }
    }
}

public class MarketIndex
{
    public string Symbol { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public double Change { get; set; }
    public Color ChangeColor => Change >= 0 ? Colors.Green : Colors.Red;
}

public class PopularStock
{
    public string Symbol { get; set; }
    public string CompanyName { get; set; }
    public double Price { get; set; }
    public double Change { get; set; }
    public ImageSource AvatarSource { get; set; }
    public Color ChangeColor => Change >= 0 ? Colors.Green : Colors.Red;
}
