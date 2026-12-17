using ReadingTracker.Models;
using ReadingTracker.ViewModels;

namespace ReadingTracker.Views;

// Receives the book sent with key "Book"
[QueryProperty(nameof(Book), "Book")]
public partial class EditBookPage : ContentPage
{
    private readonly EditBookViewModel _viewModel = new();
    private bool _loaded;

    // Set by Shell after the constructor, before the page appears
    public LibraryBook? Book { get; set; }

    public EditBookPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded || Book == null) return;

        _viewModel.Load(Book); // fill the controls
        _loaded = true;
    }

    // Save: only go back if it worked; otherwise ErrorMessage shows why
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        bool saved = await _viewModel.SaveAsync();
        if (saved)
            await Shell.Current.GoToAsync(".."); // back to the Library
    }

    // Cancel: just leave. Nothing was changed because we only edit a copy.
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}