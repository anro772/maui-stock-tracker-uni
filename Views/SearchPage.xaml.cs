using maui.Services;
using maui.Models;
using maui.Helpers;
using System.Collections.ObjectModel;

namespace maui.Views;

public partial class SearchPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private readonly DatabaseService _databaseService;
    private ObservableCollection<SearchResultItem> _searchResults;
    private SearchResultItem _selectedResult;

    public SearchPage()
    {
        InitializeComponent();
        _finnhubService = App.ServiceProvider.GetService<FinnhubService>();
        _databaseService = App.ServiceProvider.GetService<DatabaseService>();

        _searchResults = new ObservableCollection<SearchResultItem>();
        SearchResultsList.ItemsSource = _searchResults;
    }

    private async void OnSearchButtonPressed(object sender, EventArgs e)
    {
        await PerformSearchAsync();
    }

    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        // Optional: implement debounced search
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            _searchResults.Clear();
            ResultsCountLabel.Text = "Enter a stock symbol or company name";
        }
    }

    private async Task PerformSearchAsync()
    {
        var query = StockSearchBar.Text?.Trim();
        if (string.IsNullOrWhiteSpace(query))
        {
            await DisplayAlert("Search", "Please enter a search term", "OK");
            return;
        }

        try
        {
            ResultsCountLabel.Text = "Searching...";
            _searchResults.Clear();

            var results = await _finnhubService.SearchSymbolAsync(query);

            if (results?.Result != null && results.Result.Count > 0)
            {
                foreach (var result in results.Result.Take(20)) // Limit to 20 results
                {
                    _searchResults.Add(new SearchResultItem
                    {
                        Symbol = result.Symbol,
                        Description = result.Description,
                        Type = result.Type,
                        AvatarSource = StockAvatarHelper.GenerateAvatar(result.Symbol, 40)
                    });
                }
                ResultsCountLabel.Text = $"Found {results.Count} results (showing {_searchResults.Count})";
            }
            else
            {
                ResultsCountLabel.Text = "No results found";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Search failed: {ex.Message}", "OK");
            ResultsCountLabel.Text = "Search failed";
        }
    }

    private void OnResultTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is SearchResultItem result)
        {
            _selectedResult = result;
            AddToWatchlistButton.IsVisible = true;
            AddToWatchlistButton.Text = $"Add {result.Symbol} to Watchlist";
        }
    }

    private async void OnAddToWatchlistClicked(object sender, EventArgs e)
    {
        if (_selectedResult == null)
        {
            await DisplayAlert("Error", "Please select a stock first", "OK");
            return;
        }

        try
        {
            // Check if already in watchlist
            var existingStock = await _databaseService.GetWatchlistStockAsync(_selectedResult.Symbol);
            if (existingStock != null)
            {
                await DisplayAlert("Info", $"{_selectedResult.Symbol} is already in your watchlist", "OK");
                return;
            }

            // Get current quote
            var quote = await _finnhubService.GetQuoteAsync(_selectedResult.Symbol);

            // Add to watchlist
            var watchlistStock = new WatchlistStock
            {
                Symbol = _selectedResult.Symbol,
                CompanyName = _selectedResult.Description,
                CurrentPrice = quote?.CurrentPrice ?? 0,
                AddedDate = DateTime.Now,
                LastUpdated = DateTime.Now
            };

            await _databaseService.AddToWatchlistAsync(watchlistStock);
            await DisplayAlert("Success", $"{_selectedResult.Symbol} added to watchlist", "OK");

            AddToWatchlistButton.IsVisible = false;
            _selectedResult = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to add to watchlist: {ex.Message}", "OK");
        }
    }
}

public class SearchResultItem
{
    public string Symbol { get; set; }
    public string Description { get; set; }
    public string Type { get; set; }
    public ImageSource AvatarSource { get; set; }
}
