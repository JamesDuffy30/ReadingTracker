using ReadingTracker.ViewModels;
using ReadingTracker.Models;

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

    // Tap a book -> open the edit page with that book
    private async void OnBookSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not LibraryBook book) return;

        var parameters = new Dictionary<string, object> { { "Book", book } };
        await Shell.Current.GoToAsync(nameof(EditBookPage), parameters);

        ((CollectionView)sender).SelectedItem = null; // clear so it can be tapped again
    }


    // Runs when a book's Remove button is clicked
    private async void OnRemoveClicked(object sender, EventArgs e)
    {
        // Each button's BindingContext is the book in its row
        if (((Button)sender).BindingContext is not LibraryBook book) return;

        // Accept/Cancel version of DisplayAlertAsync returns true if "Remove" was pressed
        bool confirm = await DisplayAlertAsync(
            "Remove book",
            $"Remove \"{book.Title}\" from your library?",
            "Remove", "Cancel");

        if (!confirm) return;

        await _viewModel.RemoveBookAsync(book);
    }
}