using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ReadingTracker.Models;
public enum ReadingStatus
{
    WantToRead,
    Reading,
    Completed
}

// One book in the user's library
public class LibraryBook
{
    public string Key { get; set; } = "";            // Open Library's id for the book, used to stop duplicates
    public string Title { get; set; } = "";
    public string Author { get; set; } = "Unknown author";
    public int? FirstPublishYear { get; set; }       // ? = allowed to be empty (some books have no year)
    public int? CoverId { get; set; }                // Open Library cover number, may be missing
    public string? CustomCoverPath { get; set; }     // user's own image (added later with FilePicker)

    public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead; // default status
    public int CurrentPage { get; set; }
    public int? TotalPages { get; set; }             // user enters this
    public int? Rating { get; set; }                 // 1-5, empty = not rated yet
    public string Review { get; set; } = "";

    public DateTime DateAdded { get; set; } = DateTime.Now; // set automatically when created
    public DateTime? DateCompleted { get; set; }            // filled in when marked Completed (for stats)

    // --- Helpers for showing on screen

    // The image to show: custom cover if set and the file exists, else Open Library cover, else placeholder
    [JsonIgnore]
    public ImageSource CoverSource
    {
        get
        {
            if (!string.IsNullOrEmpty(CustomCoverPath))
            {
                // CustomCoverPath stores just the file name; rebuild the full path (Week 10 notes)
                string path = Path.Combine(FileSystem.AppDataDirectory, CustomCoverPath);
                if (File.Exists(path))
                    return ImageSource.FromStream(() => File.OpenRead(path));
            }

            return CoverId.HasValue
                ? ImageSource.FromUri(new Uri($"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg"))
                : ImageSource.FromFile("dotnet_bot.png");
        }
    }

    // Readable status for the screen
    [JsonIgnore]
    public string StatusText => Status switch
    {
        ReadingStatus.Reading => "Currently Reading",
        ReadingStatus.Completed => "Completed",
        _ => "Want to Read"
    };

    // e.g. "Page 50 of 300", "Page 50", or "" if not started
    [JsonIgnore]
    public string ProgressText =>
        TotalPages.HasValue && TotalPages > 0
            ? $"Page {CurrentPage} of {TotalPages}"
            : CurrentPage > 0 ? $"Page {CurrentPage}" : "";

    // Makes a separate copy of this book (so we can edit the copy, not the original)
    public LibraryBook Clone() => (LibraryBook)MemberwiseClone();
}
