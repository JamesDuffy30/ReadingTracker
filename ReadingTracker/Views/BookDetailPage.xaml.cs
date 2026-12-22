using ReadingTracker.Models;
using ReadingTracker.ViewModels;

namespace ReadingTracker.Views;

// Receives the value sent with key "Book" into the Book property below
[QueryProperty(nameof(Book), "Book")]
public partial class BookDetailPage : ContentPage
{
    private readonly BookDetailViewModel _viewModel = new();
    private bool _loaded; // only load once

    // Set by Shell AFTER the constructor, BEFORE the page appears
    public BookSearchResult? Book { get; set; }

    public BookDetailPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
        _viewModel.ShowAlert += OnShowAlert; // subscribe to the ViewModel's event
    }

    //Animation
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded || Book == null) return;

        DetailLayout.Opacity = 0;                 // start invisible
        await _viewModel.LoadAsync(Book);
        _loaded = true;
        await DetailLayout.FadeToAsync(1, 400);   // fade in over 400ms
    }

    // Runs when the ViewModel raises ShowAlert
    private async void OnShowAlert(string title, string message, string cancel)
    {
        await DisplayAlertAsync(title, message, cancel);
    }
}