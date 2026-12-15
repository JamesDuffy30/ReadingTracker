using ReadingTracker.ViewModels;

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
}