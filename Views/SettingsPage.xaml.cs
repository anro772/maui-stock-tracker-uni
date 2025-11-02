using maui.Services;

namespace maui.Views;

public partial class SettingsPage : ContentPage
{
    private readonly DatabaseService _databaseService;

    public SettingsPage()
    {
        InitializeComponent();
        _databaseService = App.ServiceProvider.GetService<DatabaseService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSettingsAsync();
    }

    private async Task LoadSettingsAsync()
    {
        try
        {
            // Load alerts setting
            var alertsEnabled = await _databaseService.GetSettingAsync("AlertsEnabled");
            AlertsSwitch.IsToggled = alertsEnabled == "true";

            // Load refresh interval
            var refreshInterval = await _databaseService.GetSettingAsync("RefreshInterval");
            if (double.TryParse(refreshInterval, out double interval))
            {
                RefreshSlider.Value = interval;
                RefreshValueLabel.Text = $"{interval:F0} minutes";
            }

            // API key is not loaded for security (write-only)
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to load settings: {ex.Message}", "OK");
        }
    }

    private async void OnAlertsToggled(object sender, ToggledEventArgs e)
    {
        try
        {
            await _databaseService.SaveSettingAsync("AlertsEnabled", e.Value.ToString().ToLower());

            var status = e.Value ? "enabled" : "disabled";
            await DisplayAlert("Settings", $"Price alerts {status}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save setting: {ex.Message}", "OK");
        }
    }

    private async void OnRefreshSliderChanged(object sender, ValueChangedEventArgs e)
    {
        var value = Math.Round(e.NewValue);
        RefreshValueLabel.Text = $"{value:F0} minutes";

        try
        {
            await _databaseService.SaveSettingAsync("RefreshInterval", value.ToString());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to save refresh interval: {ex.Message}");
        }
    }

    private async void OnSaveApiKeyClicked(object sender, EventArgs e)
    {
        var apiKey = ApiKeyEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            await DisplayAlert("Error", "Please enter an API key", "OK");
            return;
        }

        try
        {
            await _databaseService.SaveSettingAsync("CustomApiKey", apiKey);
            await DisplayAlert("Success", "API key saved successfully", "OK");
            ApiKeyEntry.Text = string.Empty;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save API key: {ex.Message}", "OK");
        }
    }
}
