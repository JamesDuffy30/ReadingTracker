using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.ViewModels;

// ViewModel for editing a library book's status, progress, rating and review
public class EditBookViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private LibraryBook? _original; // the book as it is in the library
    private LibraryBook? _book;
    private int _statusIndex;
    private string _currentPageText = "";
    private string _totalPagesText = "";
    private int _ratingIndex;
    private string _review = "";
    private string _errorMessage = "";
    private string? _newCoverFile;     // file name of a newly picked cover (not saved yet)
    private ImageSource? _coverPreview;

    // Picker options. Order matches the ReadingStatus enum (0, 1, 2)
    public List<string> StatusOptions { get; } = new()
    {
        "Want to Read", "Currently Reading", "Completed"
    };

    // Index 0 = not rated, index 1-5 = that many stars
    public List<string> RatingOptions { get; } = new()
    {
        "Not rated", "★", "★★", "★★★", "★★★★", "★★★★★"
    };

    // Shown at the top (cover, title, author). Not edited.
    public LibraryBook? Book
    {
        get => _book;
        set { _book = value; OnPropertyChanged(); }
    }

    // The cover shown on this page (changes straight away when a new image is picked)
    public ImageSource? CoverPreview
    {
        get => _coverPreview;
        set { _coverPreview = value; OnPropertyChanged(); }
    }

    public int StatusIndex
    {
        get => _statusIndex;
        set { if (_statusIndex == value) return; _statusIndex = value; OnPropertyChanged(); }
    }

    // Text, not int, so we can check what the user typed before using it
    public string CurrentPageText
    {
        get => _currentPageText;
        set { if (_currentPageText == value) return; _currentPageText = value; OnPropertyChanged(); }
    }

    public string TotalPagesText
    {
        get => _totalPagesText;
        set { if (_totalPagesText == value) return; _totalPagesText = value; OnPropertyChanged(); }
    }

    public int RatingIndex
    {
        get => _ratingIndex;
        set { if (_ratingIndex == value) return; _ratingIndex = value; OnPropertyChanged(); }
    }

    public string Review
    {
        get => _review;
        set { if (_review == value) return; _review = value; OnPropertyChanged(); }
    }

    // Red message if something the user typed isn't valid
    public string ErrorMessage
    {
        get => _errorMessage;
        set { if (_errorMessage == value) return; _errorMessage = value; OnPropertyChanged(); }
    }

    // Called by the page in OnAppearing: fills the controls with the book's current values
    public void Load(LibraryBook book)
    {
        _original = book;
        Book = book;
        CoverPreview = book.CoverSource;
        _newCoverFile = null;
        StatusIndex = (int)book.Status; // enum -> 0, 1 or 2
        CurrentPageText = book.CurrentPage > 0 ? book.CurrentPage.ToString() : "";
        TotalPagesText = book.TotalPages?.ToString() ?? "";
        RatingIndex = book.Rating ?? 0; // null (not rated) -> 0
        Review = book.Review;
        ErrorMessage = "";
    }

    // Called by the page after it has copied the picked image into app storage
    public void SetNewCover(string fileName)
    {
        _newCoverFile = fileName;
        string path = Path.Combine(FileSystem.AppDataDirectory, fileName);
        CoverPreview = ImageSource.FromStream(() => File.OpenRead(path)); // preview it now
    }

    // Checks the input, then saves. Returns true if saved (so the page can go back).
    public async Task<bool> SaveAsync()
    {
        if (_original == null) return false;
        ErrorMessage = "";

        

        // Current page: blank = 0, otherwise must be a whole number 0 or more
        int currentPage = 0;
        if (!string.IsNullOrWhiteSpace(CurrentPageText) &&
            (!int.TryParse(CurrentPageText, out currentPage) || currentPage < 0))
        {
            ErrorMessage = "Current page must be a whole number (0 or more).";
            return false;
        }

        // Total pages: blank = unknown (null), otherwise must be above 0
        int? totalPages = null;
        if (!string.IsNullOrWhiteSpace(TotalPagesText))
        {
            if (!int.TryParse(TotalPagesText, out int total) || total <= 0)
            {
                ErrorMessage = "Total pages must be a whole number above 0.";
                return false;
            }
            totalPages = total;
        }

        if (totalPages.HasValue && currentPage > totalPages)
        {
            ErrorMessage = "Current page can't be more than the total pages.";
            return false;
        }

        // --- Build the updated book on a COPY
        LibraryBook updated = _original.Clone();
        updated.Status = (ReadingStatus)StatusIndex;    // 0, 1 or 2
        updated.CurrentPage = currentPage;
        updated.TotalPages = totalPages;
        updated.Rating = RatingIndex == 0 ? null : RatingIndex;
        updated.Review = (Review ?? "").Trim();

        if (_newCoverFile != null) updated.CustomCoverPath = _newCoverFile; // only changes if one was picked

        if (updated.Status == ReadingStatus.Completed)
        {
            updated.DateCompleted ??= DateTime.Now;     // ??= only sets it if it's empty (keeps the first completed date)
            if (updated.TotalPages.HasValue)
                updated.CurrentPage = updated.TotalPages.Value; // finished = on the last page
        }
        else
        {
            updated.DateCompleted = null; // not completed any more
        }

        // --- Save ---
        bool saved = await LibraryService.ReplaceAsync(_original, updated);
        if (!saved)
        {
            ErrorMessage = "Couldn't save your changes. Please try again.";
            return false;
        }
        return true;
    }
}