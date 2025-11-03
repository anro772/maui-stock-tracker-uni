using maui.Services;
using maui.Models;

namespace maui.Views;

public partial class NewsPage : ContentPage
{
    private readonly FinnhubService _finnhubService;
    private string _currentCategory = "general";
    private List<FinnhubNews> _allNews;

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
            _allNews = await _finnhubService.GetMarketNewsAsync(_currentCategory);
            DisplayNews(_allNews);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load news: {ex.Message}", "OK");
        }
    }

    private void DisplayNews(List<FinnhubNews> newsList)
    {
        NewsTableView.Root.Clear();

        if (newsList == null || newsList.Count == 0)
        {
            var emptySection = new TableSection("No News Available");
            NewsTableView.Root.Add(emptySection);
            return;
        }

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
            Padding = 10,
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = 60 },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 10
        };

        // Thumbnail image
        var image = new Image
        {
            Source = !string.IsNullOrEmpty(news.Image) ? news.Image : "chart_up.png",
            WidthRequest = 60,
            HeightRequest = 60,
            Aspect = Aspect.AspectFill
        };
        Grid.SetColumn(image, 0);

        // Text content
        var stack = new VerticalStackLayout
        {
            Spacing = 5
        };

        var headline = new Label
        {
            Text = news.Headline,
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            LineBreakMode = LineBreakMode.TailTruncation,
            MaxLines = 2
        };

        var summary = new Label
        {
            Text = news.Summary,
            FontSize = 12,
            TextColor = Colors.Gray,
            LineBreakMode = LineBreakMode.TailTruncation,
            MaxLines = 2
        };

        var date = new Label
        {
            Text = DateTimeOffset.FromUnixTimeSeconds(news.Datetime).LocalDateTime.ToString("MMM dd, HH:mm"),
            FontSize = 10,
            TextColor = Colors.Gray
        };

        stack.Children.Add(headline);
        stack.Children.Add(summary);
        stack.Children.Add(date);
        Grid.SetColumn(stack, 1);

        grid.Children.Add(image);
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

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        // Filter news by selected date
        var selectedDate = e.NewDate.Date;
        var filteredNews = _allNews.Where(n =>
        {
            var newsDate = DateTimeOffset.FromUnixTimeSeconds(n.Datetime).LocalDateTime.Date;
            return newsDate == selectedDate;
        }).ToList();

        if (filteredNews.Count == 0)
        {
            // If no news for exact date, show news from that week
            var startOfWeek = selectedDate.AddDays(-(int)selectedDate.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(7);

            filteredNews = _allNews.Where(n =>
            {
                var newsDate = DateTimeOffset.FromUnixTimeSeconds(n.Datetime).LocalDateTime.Date;
                return newsDate >= startOfWeek && newsDate < endOfWeek;
            }).ToList();
        }

        DisplayNews(filteredNews);
    }
}
