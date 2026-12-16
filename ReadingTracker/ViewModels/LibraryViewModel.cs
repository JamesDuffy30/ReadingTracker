using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.ViewModels;

// ViewModel for the Library page: shows the user's books with search, filter and sort
public class LibraryViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // The page subscribes to this to show alerts
    public event Action<string, string, string>? ShowAlert;

    private ObservableCollection<LibraryBook> _books = new();
    private string _searchText = "";
    private int _selectedStatusIndex = 0; // 0 = "All"
    private string _infoText = "";
    private string _sortText = "";

    // Options for the status filter Picker
    public List<string> StatusFilters { get; } = new()
    {
        "All", "Want to Read", "Currently Reading", "Completed"
    };

    // The books currently shown 
    public ObservableCollection<LibraryBook> Books
    {
        get => _books;
        set
        {
            _books = value;
            OnPropertyChanged();
        }
    }

    // Search box text. Filters straight away
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value) return;
            _searchText = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    // Which status filter is picked
    public int SelectedStatusIndex
    {
        get => _selectedStatusIndex;
        set
        {
            if (_selectedStatusIndex == value) return;
            _selectedStatusIndex = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    // "3 books", or a message when there's nothing to show
    public string InfoText
    {
        get => _infoText;
        set
        {
            if (_infoText == value) return;
            _infoText = value;
            OnPropertyChanged();
        }
    }

    // Sorted by Title
    public string SortText
    {
        get => _sortText;
        set
        {
            if (_sortText == value) return;
            _sortText = value;
            OnPropertyChanged();
        }
    }

    // Called by the page every time it appears
    public async Task LoadAsync()
    {
        await LibraryService.LoadAsync();                     // only reads the file the first time
        SortText = $"Sorted by {SettingsService.LibrarySort}"; // picks up changes from Settings
        ApplyFilters();                                       // picks up books added from Search
    }

    // Removes a book 
    public async Task RemoveBookAsync(LibraryBook book)
    {
        bool saved = await LibraryService.RemoveAsync(book);

        if (!saved)
        {
            ShowAlert?.Invoke("Error", "Couldn't remove the book. Please try again.", "OK");
            return;
        }

        ApplyFilters(); // refresh the list and count
    }

    // Builds the list to show: filter by status, then search, then sort
    private void ApplyFilters()
    {
        IEnumerable<LibraryBook> query = LibraryService.Books;

        // 1. Status filter 
        if (SelectedStatusIndex > 0 && SelectedStatusIndex < StatusFilters.Count)
        {
            string status = StatusFilters[SelectedStatusIndex];
            query = query.Where(b => b.StatusText == status);
        }

        // 2. Search by title or author, ignoring upper/lower case
        string search = (SearchText ?? "").Trim();
        if (search.Length > 0)
        {
            query = query.Where(b =>
                b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        // 3. Sort using the setting from the Settings page
        query = SettingsService.LibrarySort switch
        {
            "Author" => query.OrderBy(b => b.Author),
            "Date added" => query.OrderByDescending(b => b.DateAdded), // newest first
            "Rating" => query.OrderByDescending(b => b.Rating ?? 0),   // unrated counts as 0
            _ => query.OrderBy(b => b.Title)
        };

        Books = new ObservableCollection<LibraryBook>(query);

        // Message for the user
        if (LibraryService.Books.Count == 0)
            InfoText = "Your library is empty. Search for books to add some!";
        else if (Books.Count == 0)
            InfoText = "No books match your search or filter.";
        else
            InfoText = Books.Count == 1 ? "1 book" : $"{Books.Count} books";
    }
}