using ReadingTracker.ViewModels;
using ReadingTracker.Models;

namespace ReadingTracker.Views;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel _viewModel;

    public SearchPage()
    {
        InitializeComponent();
        _viewModel = new SearchViewModel();
        BindingContext = _viewModel; // the page's bindings now look in the ViewModel
    }

    // Runs when a result is tapped: opens the detail page with that book
    private async void OnResultSelected(object sender, SelectionChangedEventArgs e)
    {
        // if it isn't a BookSearchResult (e.g. the selection was just cleared), stop
        if (e.CurrentSelection.FirstOrDefault() is not BookSearchResult book) return;

        // key "Book" must match the [QueryProperty] on BookDetailPage
        var parameters = new Dictionary<string, object> { { "Book", book } };
        await Shell.Current.GoToAsync(nameof(BookDetailPage), parameters);

        ((CollectionView)sender).SelectedItem = null; // clear so the same book can be tapped again
    }
}