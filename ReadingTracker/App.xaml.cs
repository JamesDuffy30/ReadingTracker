using ReadingTracker.Services;

namespace ReadingTracker;

public partial class App : Application
{
    // One HttpClient shared by the whole app (static = only one, use it anywhere as App.Http)
    public static HttpClient Http { get; } = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(15) // give up if no answer in 15s
    };

    public App()
    {
        InitializeComponent();
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0"); // sent with every request, Open Library asks for it
        SettingsService.ApplyTheme(); // load the saved theme
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}