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
        await _viewModel.LoadAsync();
    }
}