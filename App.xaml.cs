namespace QuoteOfTheDay;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    // Modern .NET 9 way to set the initial window and root page
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}