using ReadingTracker.ViewModels;

namespace ReadingTracker.Views;

public partial class StatsPage : ContentPage
{
    private readonly StatsViewModel _viewModel = new();

    public StatsPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    // Recalculate every time the tab is opened (picks up edits and goal changes)
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        StatsLayout.Opacity = 0;          // start invisible...
        StatsLayout.TranslationY = 30;    // 30 pixels lower

        await _viewModel.LoadAsync();

        // fade in and slide up at the same time
        await Task.WhenAll(
            StatsLayout.FadeToAsync(1, 400),
            StatsLayout.TranslateToAsync(0, 0, 400, Easing.CubicOut));
    }
}