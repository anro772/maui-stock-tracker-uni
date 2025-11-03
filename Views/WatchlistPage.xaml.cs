using maui.Services;
using maui.Models;
using maui.Helpers;
using System.Collections.ObjectModel;

namespace maui.Views;

public partial class WatchlistPage : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly FinnhubService _finnhubService;
    private ObservableCollection<WatchlistItemViewModel> _watchlistItems;
    private WatchlistItemViewModel _selectedItem;

    public WatchlistPage()
    {
        InitializeComponent();
        _databaseService = App.ServiceProvider.GetService<DatabaseService>();
        _finnhubService = App.ServiceProvider.GetService<FinnhubService>();

        _watchlistItems = new ObservableCollection<WatchlistItemViewModel>();
        WatchlistCollection.ItemsSource = _watchlistItems;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadWatchlistAsync();
    }

    private async Task LoadWatchlistAsync()
    {
        try
        {
            var watchlistStocks = await _databaseService.GetWatchlistAsync();
            _watchlistItems.Clear();

            if (watchlistStocks.Count == 0)
            {
                EmptyStateLabel.IsVisible = true;
                return;
            }

            EmptyStateLabel.IsVisible = false;

            foreach (var stock in watchlistStocks)
            {
                // Try to get fresh quote
                var quote = await _finnhubService.GetQuoteAsync(stock.Symbol);

                if (quote != null)
                {
                    stock.CurrentPrice = quote.CurrentPrice;
                    stock.LastUpdated = DateTime.Now;
                    await _databaseService.UpdateWatchlistStockAsync(stock);
                }

                _watchlistItems.Add(new WatchlistItemViewModel
                {
                    Id = stock.Id,
                    Symbol = stock.Symbol,
                    CompanyName = stock.CompanyName,
                    CurrentPrice = stock.CurrentPrice,
                    PriceAlert = stock.PriceAlert,
                    LastUpdated = stock.LastUpdated,
                    AvatarSource = StockAvatarHelper.GenerateAvatar(stock.Symbol, 30)
                });
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load watchlist: {ex.Message}", "OK");
        }
    }

    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadWatchlistAsync();
        WatchlistRefreshView.IsRefreshing = false;
    }

    private void OnStockSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is WatchlistItemViewModel item)
        {
            _selectedItem = item;
        }
    }

    private async void OnSetAlertClicked(object sender, EventArgs e)
    {
        if (_selectedItem == null)
        {
            await DisplayAlert("Info", "Please select a stock from your watchlist first", "OK");
            return;
        }

        if (!double.TryParse(PriceAlertEntry.Text, out double alertPrice) || alertPrice <= 0)
        {
            await DisplayAlert("Error", "Please enter a valid price", "OK");
            return;
        }

        try
        {
            var stock = await _databaseService.GetWatchlistStockAsync(_selectedItem.Symbol);
            if (stock != null)
            {
                stock.PriceAlert = alertPrice;
                await _databaseService.UpdateWatchlistStockAsync(stock);

                await DisplayAlert("Success",
                    $"Alert set for {_selectedItem.Symbol} at ${alertPrice:F2}",
                    "OK");

                PriceAlertEntry.Text = string.Empty;
                await LoadWatchlistAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to set alert: {ex.Message}", "OK");
        }
    }

    private async void OnRemoveClicked(object sender, EventArgs e)
    {
        if (_selectedItem == null)
        {
            await DisplayAlert("Info", "Please select a stock from your watchlist first", "OK");
            return;
        }

        await RemoveStockAsync(_selectedItem);
    }

    private async void OnDeleteSwipeInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.BindingContext is WatchlistItemViewModel item)
        {
            await RemoveStockAsync(item);
        }
    }

    private async Task RemoveStockAsync(WatchlistItemViewModel item)
    {
        bool confirm = await DisplayAlert("Confirm",
            $"Remove {item.Symbol} from watchlist?",
            "Yes", "No");

        if (confirm)
        {
            try
            {
                var stock = await _databaseService.GetWatchlistStockAsync(item.Symbol);
                if (stock != null)
                {
                    await _databaseService.DeleteWatchlistStockAsync(stock);
                    _selectedItem = null; // Clear selection
                    WatchlistCollection.SelectedItem = null;
                    await LoadWatchlistAsync();
                    await DisplayAlert("Success", $"{item.Symbol} removed from watchlist", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete: {ex.Message}", "OK");
            }
        }
    }
}

public class WatchlistItemViewModel
{
    public int Id { get; set; }
    public string Symbol { get; set; }
    public string CompanyName { get; set; }
    public double CurrentPrice { get; set; }
    public double? PriceAlert { get; set; }
    public DateTime LastUpdated { get; set; }
    public ImageSource AvatarSource { get; set; }

    public string PriceDisplay => $"${CurrentPrice:F2}";
    public string LastUpdatedDisplay => $"Updated: {LastUpdated:HH:mm}";
    public bool HasAlert => PriceAlert.HasValue;
    public string AlertText => PriceAlert.HasValue ? $"Alert: ${PriceAlert:F2}" : string.Empty;
}
