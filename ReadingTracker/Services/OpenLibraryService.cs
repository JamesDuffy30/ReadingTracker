using System.Diagnostics;
using System.Net.Http.Json;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Talks to the Open Library Search API
public static class OpenLibraryService
{
    // Searches by title.
    // Returns the results, an empty list if nothing matched, or null if the request failed.
    public static async Task<List<BookSearchResult>?> SearchByTitleAsync(string title)
    {
        string url = "https://openlibrary.org/search.json" +
                     $"?title={Uri.EscapeDataString(title)}" + // makes spaces etc. safe for a URL
                     "&fields=key,title,author_name,first_publish_year,cover_i,edition_count" +
                     "&limit=20";

        try
        {
            // download the JSON and deserialise it into a SearchResponse
            SearchResponse? response = await App.Http.GetFromJsonAsync<SearchResponse>(url);
            return response?.Docs ?? new List<BookSearchResult>();
        }
        catch (Exception ex) // no internet, timeout, server error, bad JSON
        {
            Debug.WriteLine($"Search failed: {ex.Message}");
            return null;
        }
    }
}