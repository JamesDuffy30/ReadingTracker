using ReadingTracker.ViewModels;

namespace ReadingTracker.Views;

public partial class LibraryPage : ContentPage
{
    private readonly LibraryViewModel _viewModel = new();

    public LibraryPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
        _viewModel.ShowAlert += OnShowAlert; // subscribe to the ViewModel's alerts
    }

    // Runs every time the tab is shown, so new books from Search and sort changes appear
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }

    private async void OnShowAlert(string title, string message, string cancel)
    {
        await DisplayAlertAsync(title, message, cancel);
    }
}