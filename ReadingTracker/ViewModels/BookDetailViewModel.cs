using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.ViewModels;

// ViewModel for the book detail page
public class BookDetailViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // The page subscribes to this to show alerts (a ViewModel can't show them itself)
    public event Action<string, string, string>? ShowAlert;

    private BookSearchResult? _book;
    private bool _isInLibrary;

    // The book being shown
    public BookSearchResult? Book
    {
        get => _book;
        set
        {
            _book = value;
            OnPropertyChanged();
        }
    }

    // True if this book is already in the library
    public bool IsInLibrary
    {
        get => _isInLibrary;
        set
        {
            if (_isInLibrary == value) return;
            _isInLibrary = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanAdd)); // CanAdd depends on this, so notify it too
        }
    }

    // Linked property: always the opposite of IsInLibrary
    public bool CanAdd => !IsInLibrary;

    public Command AddToLibraryCommand { get; }

    public BookDetailViewModel()
    {
        AddToLibraryCommand = new Command(async () => await AddToLibraryAsync());
    }

    // Called by the page in OnAppearing with the book that was sent
    public async Task LoadAsync(BookSearchResult book)
    {
        Book = book;
        await LibraryService.LoadAsync();                // make sure the library is loaded first
        IsInLibrary = LibraryService.Contains(book.Key);
    }

    private async Task AddToLibraryAsync()
    {
        if (Book == null || IsInLibrary) return; // nothing to add / already added

        // Copy the search result's details into a new library book
        var libraryBook = new LibraryBook
        {
            Key = Book.Key,
            Title = Book.Title,
            Author = Book.AuthorText,           
            FirstPublishYear = Book.FirstPublishYear,
            CoverId = Book.CoverId
        };

        bool saved = await LibraryService.AddAsync(libraryBook);

        if (saved)
            IsInLibrary = true; // hides the button, shows "In your library"
        else
            ShowAlert?.Invoke("Error", "Couldn't save the book to your library. Please try again.", "OK");
    }
}