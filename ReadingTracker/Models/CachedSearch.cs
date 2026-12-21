namespace ReadingTracker.Models;

// One saved search: the results and when we got them
public class CachedSearch
{
    public DateTime RetrievedAt { get; set; }
    public List<BookSearchResult> Results { get; set; } = new();
}