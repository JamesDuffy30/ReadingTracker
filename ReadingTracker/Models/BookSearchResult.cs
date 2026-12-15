using System.Text.Json.Serialization;

namespace ReadingTracker.Models;

// The whole response: { "numFound": ..., "docs": [ ... ] }
public class SearchResponse
{
    [JsonPropertyName("numFound")]
    public int NumFound { get; set; }

    [JsonPropertyName("docs")]
    public List<BookSearchResult> Docs { get; set; } = new();
}

// One book inside "docs"
public class BookSearchResult
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = "";

    [JsonPropertyName("title")]
    public string Title { get; set; } = "Untitled";

    [JsonPropertyName("author_name")]
    public List<string>? AuthorNames { get; set; }  // a list, books can have several authors; may be missing

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }       // may be missing

    [JsonPropertyName("cover_i")]
    public int? CoverId { get; set; }                // may be missing (no cover)

    [JsonPropertyName("edition_count")]
    public int? EditionCount { get; set; }

    // --- Helper properties for showing on screen (not from the API, so not saved) ---

    // "A, B" if there are authors, otherwise "Unknown author"
    [JsonIgnore]
    public string AuthorText =>
        AuthorNames != null && AuthorNames.Count > 0
            ? string.Join(", ", AuthorNames)
            : "Unknown author";

    [JsonIgnore]
    public string YearText =>
        FirstPublishYear.HasValue ? FirstPublishYear.Value.ToString() : "Year unknown";

    // Cover image web address, or a placeholder image if there's no cover
    [JsonIgnore]
    public string CoverUrl =>
        CoverId.HasValue
            ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg"
            : "dotnet_bot.png"; // temporary placeholder, we'll swap in a proper one later

    // Bigger cover for the detail page (-L = large)
    [JsonIgnore]
    public string LargeCoverUrl =>
        CoverId.HasValue
            ? $"https://covers.openlibrary.org/b/id/{CoverId}-L.jpg"
            : "dotnet_bot.png";

    // "520 editions", or a fallback if missing
    [JsonIgnore]
    public string EditionText =>
        EditionCount.HasValue ? $"{EditionCount} editions" : "Editions unknown";
}