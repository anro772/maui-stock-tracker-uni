namespace maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute("stockdetail", typeof(Views.StockDetailPage));
    }
}
