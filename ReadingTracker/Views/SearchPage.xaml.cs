using ReadingTracker.Services;

namespace ReadingTracker.Views;

public partial class SearchPage : ContentPage
{
    public SearchPage()
    {
        InitializeComponent();
    }

    // Runs when Search is clicked or Enter is pressed
    private async void OnSearchClicked(object sender, EventArgs e)
    {
        string title = SearchEntry.Text?.Trim() ?? ""; // Trim = remove spaces at start/end

        // Don't send pointless requests to the API
        if (title.Length < 2)
        {
            StatusLabel.Text = "Please enter at least 2 characters.";
            return;
        }

        SetLoading(true);
        StatusLabel.Text = "";

        var results = await OpenLibraryService.SearchByTitleAsync(title); // UI stays responsive while waiting

        SetLoading(false);

        if (results == null) // request failed
        {
            StatusLabel.Text = "Couldn't reach Open Library. Check your connection and try again.";
            ResultsView.ItemsSource = null;
            return;
        }

        StatusLabel.Text = results.Count == 0
            ? $"No books found for \"{title}\"."
            : $"{results.Count} results";

        ResultsView.ItemsSource = results; // give the list to the CollectionView to display
    }

    // Shows/hides the spinner and disables the button while searching
    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsRunning = isLoading;
        LoadingIndicator.IsVisible = isLoading;
        SearchButton.IsEnabled = !isLoading; // stops repeat clicks spamming the API
    }
}