using System.Diagnostics;
using System.Net.Http.Json;
using ReadingTracker.Models;

namespace ReadingTracker.Services;

// Talks to the Open Library Search API, with a local cache of previous searches
public static class OpenLibraryService
{
    private const string CacheFile = "search_cache.json";
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromHours(24); // reuse results for a day
    private static Dictionary<string, CachedSearch>? _cache; // search text -> saved results

    // Loads the cache file the first time it's needed
    private static async Task<Dictionary<string, CachedSearch>> GetCacheAsync()
    {
        _cache ??= await StorageService.LoadAsync(CacheFile, new Dictionary<string, CachedSearch>());
        return _cache;
    }

    // Returns results, an empty list if nothing matched, or null if it failed with nothing cached
    public static async Task<List<BookSearchResult>?> SearchByTitleAsync(string title)
    {
        string key = title.Trim().ToLowerInvariant(); // "Hobbit" and "hobbit " count as the same search
        var cache = await GetCacheAsync();

        // Recent saved results? Use them, no request needed
        if (cache.TryGetValue(key, out CachedSearch? cached) &&
            DateTime.Now - cached.RetrievedAt < CacheLifetime)
        {
            return cached.Results;
        }

        string url = "https://openlibrary.org/search.json" +
                     $"?title={Uri.EscapeDataString(title)}" +
                     "&fields=key,title,author_name,first_publish_year,cover_i,edition_count" +
                     "&limit=20";

        try
        {
            SearchResponse? response = await App.Http.GetFromJsonAsync<SearchResponse>(url);
            List<BookSearchResult> results = response?.Docs ?? new List<BookSearchResult>();

            // Save to the cache with the time retrieved
            cache[key] = new CachedSearch { RetrievedAt = DateTime.Now, Results = results };
            await StorageService.SaveAsync(CacheFile, cache);

            return results;
        }
        catch (Exception ex) // no internet, timeout, server error
        {
            Debug.WriteLine($"Search failed: {ex.Message}");
            return cached?.Results; // older saved results if we have them, otherwise null
        }
    }
}