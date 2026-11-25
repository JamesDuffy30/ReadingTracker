using System.Diagnostics;
using System.Net.Http.Json;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Talks to the Open Library Search API
public static class OpenLibraryService
{
    // One shared HttpClient for the whole app (making a new one each time wastes connections)
    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15) // give up if no answer in 15s
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0"); // Open Library asks for this
        return client;
    }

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
            // Downloads the JSON and deserialises it into a SearchResponse in one go
            SearchResponse? response = await Client.GetFromJsonAsync<SearchResponse>(url);
            return response?.Docs ?? new List<BookSearchResult>();
        }
        catch (Exception ex) // no internet, timeout, server down, unexpected JSON
        {
            Debug.WriteLine($"Search failed: {ex.Message}");
            return null;
        }
    }
}