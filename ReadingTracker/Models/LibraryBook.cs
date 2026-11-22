using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker.Models;
public enum ReadingStatus
{
    WantToRead,
    Reading,
    Completed
}

// One book in the user's personal library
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
    public int? TotalPages { get; set; }             // user enters this, may be unknown
    public int? Rating { get; set; }                 // 1-5, empty = not rated yet
    public string Review { get; set; } = "";

    public DateTime DateAdded { get; set; } = DateTime.Now; // set automatically when created
    public DateTime? DateCompleted { get; set; }            // filled in when marked Completed (for stats)
}
