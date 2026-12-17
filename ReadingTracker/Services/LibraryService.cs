using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Holds the user's library and saves/loads it to library.json
public static class LibraryService
{
    private const string FileName = "library.json";
    private static bool _loaded; // so we only read the file once

    // The books in the library. private set = only this class can replace the list
    public static List<LibraryBook> Books { get; private set; } = new();

    // Loads the library from file (only the first time it's called)
    public static async Task LoadAsync()
    {
        if (_loaded) return;
        Books = await StorageService.LoadAsync(FileName, new List<LibraryBook>()); // empty list if no file
        _loaded = true;
    }

    // Saves the whole library. Returns false if saving failed.
    public static Task<bool> SaveAsync() => StorageService.SaveAsync(FileName, Books);

    // True if a book with this key is already in the library
    public static bool Contains(string key) => Books.Any(b => b.Key == key);

    // Adds a book and saves. 
    public static async Task<bool> AddAsync(LibraryBook book)
    {
        Books.Add(book);
        bool saved = await SaveAsync();
        if (!saved) Books.Remove(book); // undo
        return saved;
    }

    // Removes a book and saves. If saving fails, puts it back so memory matches the file.
    public static async Task<bool> RemoveAsync(LibraryBook book)
    {
        int index = Books.IndexOf(book);
        if (index < 0) return true; // not in the library, nothing to do

        Books.RemoveAt(index);
        bool saved = await SaveAsync();
        if (!saved) Books.Insert(index, book); // undo, back in the same position
        return saved;
    }

    // Swaps a book for an updated version in the same position, then saves.
    // If saving fails, puts the old one back.
    public static async Task<bool> ReplaceAsync(LibraryBook oldBook, LibraryBook newBook)
    {
        int index = Books.IndexOf(oldBook);
        if (index < 0) return false; // not found

        Books[index] = newBook;
        bool saved = await SaveAsync();
        if (!saved) Books[index] = oldBook; // undo
        return saved;
    }
}
