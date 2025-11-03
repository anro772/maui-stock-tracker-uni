using maui.Services;
using maui.Models;

namespace maui.Views;

public partial class NewsPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private string _currentCategory = "general";
    private List<FinnhubNews> _allNews;
    private DateTime _selectedDate = DateTime.Now.Date;

    public NewsPage()
    {
        InitializeComponent();
        _finnhubService = App.ServiceProvider.GetService<FinnhubService>();
        _allNews = new List<FinnhubNews>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadNewsAsync();
    }

    private async Task LoadNewsAsync()
    {
        try
        {
            // Show loading indicator
            NewsLoadingIndicator.IsVisible = true;
            NewsLoadingIndicator.IsRunning = true;
            EmptyNewsLabel.IsVisible = false;
            NewsTableView.IsVisible = false;

            // For date-based news, fetch company news from popular stocks
            if (_selectedDate.Date != DateTime.Now.Date)
            {
                _allNews = await LoadCompanyNewsForDateAsync(_selectedDate);
            }
            else
            {
                // For current news, use market news
                _allNews = await _finnhubService.GetMarketNewsAsync(_currentCategory);
            }

            DisplayNews(_allNews);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load news: {ex.Message}", "OK");
        }
        finally
        {
            // Hide loading indicator
            NewsLoadingIndicator.IsVisible = false;
            NewsLoadingIndicator.IsRunning = false;
        }
    }

    private async Task<List<FinnhubNews>> LoadCompanyNewsForDateAsync(DateTime date)
    {
        // Fetch company news for popular stocks on selected date
        var popularSymbols = new[] { "AAPL", "MSFT", "GOOGL", "AMZN", "TSLA", "NVDA", "META" };
        var allCompanyNews = new List<FinnhubNews>();

        var from = date.Date;
        var to = date.Date.AddDays(1);

        foreach (var symbol in popularSymbols)
        {
            var news = await _finnhubService.GetCompanyNewsAsync(symbol, from, to);
            if (news != null && news.Count > 0)
            {
                allCompanyNews.AddRange(news);
            }
        }

        // Remove duplicates based on URL
        return allCompanyNews
            .GroupBy(n => n.Url)
            .Select(g => g.First())
            .OrderByDescending(n => n.Datetime)
            .ToList();
    }

    private void DisplayNews(List<FinnhubNews> newsList)
    {
        NewsTableView.Root.Clear();

        if (newsList == null || newsList.Count == 0)
        {
            EmptyNewsLabel.IsVisible = true;
            NewsTableView.IsVisible = false;
            return;
        }

        EmptyNewsLabel.IsVisible = false;
        NewsTableView.IsVisible = true;

        // Group by source
        var groupedNews = newsList
            .GroupBy(n => n.Source ?? "Unknown")
            .Take(5); // Limit to 5 sources

        foreach (var group in groupedNews)
        {
            var section = new TableSection(group.Key);

            foreach (var news in group.Take(5)) // 5 articles per source
            {
                var cell = new ViewCell
                {
                    View = CreateNewsView(news)
                };

                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += async (s, e) => await OnNewsItemTapped(news);
                cell.View.GestureRecognizers.Add(tapGesture);

                section.Add(cell);
            }

            NewsTableView.Root.Add(section);
        }
    }

    private View CreateNewsView(FinnhubNews news)
    {
        var grid = new Grid
        {
            Padding = new Thickness(16, 20),
            Margin = new Thickness(0, 4),
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = 70 },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 14
        };

        // Thumbnail image with rounded corners
        var imageFrame = new Frame
        {
            WidthRequest = 70,
            HeightRequest = 70,
            Padding = 0,
            CornerRadius = 8,
            IsClippedToBounds = true,
            HasShadow = false,
            BorderColor = Colors.Transparent,
            Content = new Image
            {
                Source = !string.IsNullOrEmpty(news.Image) ? news.Image : "chart_up.png",
                Aspect = Aspect.AspectFill
            }
        };
        Grid.SetColumn(imageFrame, 0);

        // Text content
        var stack = new VerticalStackLayout
        {
            Spacing = 6,
            VerticalOptions = LayoutOptions.Center
        };

        var headline = new Label
        {
            Text = news.Headline,
            FontSize = 15,
            FontAttributes = FontAttributes.Bold,
            LineBreakMode = LineBreakMode.TailTruncation,
            MaxLines = 2
        };

        var summary = new Label
        {
            Text = news.Summary,
            FontSize = 13,
            TextColor = Colors.Gray,
            LineBreakMode = LineBreakMode.TailTruncation,
            MaxLines = 1,
            Opacity = 0.85
        };

        var date = new Label
        {
            Text = DateTimeOffset.FromUnixTimeSeconds(news.Datetime).LocalDateTime.ToString("MMM dd, HH:mm"),
            FontSize = 11,
            TextColor = Colors.Gray,
            Opacity = 0.7
        };

        stack.Children.Add(headline);
        stack.Children.Add(summary);
        stack.Children.Add(date);
        Grid.SetColumn(stack, 1);

        grid.Children.Add(imageFrame);
        grid.Children.Add(stack);

        return grid;
    }

    private async Task OnNewsItemTapped(FinnhubNews news)
    {
        if (!string.IsNullOrEmpty(news.Url))
        {
            try
            {
                await Browser.OpenAsync(news.Url, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Could not open article: {ex.Message}", "OK");
            }
        }
    }

    private async void OnFilterClicked(object sender, EventArgs e)
    {
        var categories = new[] { "general", "forex", "crypto", "merger" };
        var action = await DisplayActionSheet("Select Category", "Cancel", null, categories);

        if (action != null && action != "Cancel" && categories.Contains(action))
        {
            _currentCategory = action;
            FilterButton.Text = $"Category: {char.ToUpper(action[0]) + action.Substring(1)}";
            await LoadNewsAsync();
        }
    }

    private async void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        _selectedDate = e.NewDate.Date;
        await LoadNewsAsync();
    }
}
