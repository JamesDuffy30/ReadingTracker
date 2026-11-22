using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class LibraryPage : ContentPage
{
    public LibraryPage()
    {
        InitializeComponent();
    }

    // Runs every time this page is shown (e.g. switching to this tab)
    protected override async void OnAppearing()
    {
        base.OnAppearing();                // let the normal page code run first
        await LibraryService.LoadAsync();  // load books from file
        UpdateCount();
    }

    // TEMPORARY: adds a fake book to test saving
    private async void OnAddTestBookClicked(object sender, EventArgs e)
    {
        var book = new LibraryBook
        {
            Key = Guid.NewGuid().ToString(), // random unique id for the test book
            Title = "Test Book",
            Author = "Test Author"
        };

        bool saved = await LibraryService.AddAsync(book);

        if (!saved) // ! = "not", so: if saving failed
            await DisplayAlertAsync("Error", "Could not save your library.", "OK");

        UpdateCount();
    }

    private void UpdateCount()
    {
        CountLabel.Text = $"Books in library: {LibraryService.Books.Count}";
    }
}