using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.ViewModels;

// ViewModel for the Search page.
// INotifyPropertyChanged = lets the UI know when a property changes so it can update.
public class SearchViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // Raises PropertyChanged. [CallerMemberName] fills in the property's name automatically.
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // --- Backing fields ---
    private string _searchText = "";
    private bool _isBusy;
    private string _statusMessage = "";
    private ObservableCollection<BookSearchResult> _results = new();

    // --- Properties the page binds to ---

    // Bound to the Entry (two-way: typing updates this)
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value) return; // nothing changed, don't notify
            _searchText = value;
            OnPropertyChanged();
        }
    }

    // True while a search is running (shows the spinner)
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return;
            _isBusy = value;
            OnPropertyChanged();
        }
    }

    // Messages for the user, e.g. "No books found"
    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    // The search results. We replace the whole collection each search, so the setter notifies.
    public ObservableCollection<BookSearchResult> Results
    {
        get => _results;
        set
        {
            _results = value;
            OnPropertyChanged();
        }
    }

    // Bound to the Search button and the Entry's Enter key
    public Command SearchCommand { get; }

    public SearchViewModel()
    {
        // lambda so the command can run an async method
        SearchCommand = new Command(async () => await SearchAsync());
    }

    private async Task SearchAsync()
    {
        if (IsBusy) return; // already searching, stops repeat requests (rate limit)

        string title = (SearchText ?? "").Trim();
        if (title.Length < 2)
        {
            StatusMessage = "Please enter at least 2 characters.";
            return;
        }

        try
        {
            IsBusy = true;
            StatusMessage = "";

            List<BookSearchResult>? results = await OpenLibraryService.SearchByTitleAsync(title);

            if (results == null) // request failed
            {
                StatusMessage = "Couldn't reach Open Library. Check your connection and try again.";
                Results = new ObservableCollection<BookSearchResult>();
                return;
            }

            Results = new ObservableCollection<BookSearchResult>(results); // list -> ObservableCollection

            StatusMessage = results.Count == 0
                ? $"No books found for \"{title}\"."
                : $"{results.Count} results";
        }
        finally
        {
            IsBusy = false; // always runs, even after return, so the spinner never gets stuck
        }
    }
}