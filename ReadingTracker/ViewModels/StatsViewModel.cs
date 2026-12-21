using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using ReadingTracker.Models;
using ReadingTracker.Services;

namespace ReadingTracker.ViewModels;

// Works out the reading challenge and statistics from the library
public class StatsViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    // All calculated together in LoadAsync, so private set + notify at the end
    public string ChallengeTitle { get; private set; } = "";
    public string ChallengeText { get; private set; } = "";
    public double ChallengeProgress { get; private set; }  // 0 to 1 for the ProgressBar
    public string ChallengeMessage { get; private set; } = "";
    public ObservableCollection<MonthStat> MonthlyStats { get; private set; } = new();
    public string OverviewText { get; private set; } = "";
    public string PagesReadText { get; private set; } = "";
    public string AverageRatingText { get; private set; } = "";
    public string TopAuthorsText { get; private set; } = "";

    // Called every time the Stats tab appears, so it's always up to date
    public async Task LoadAsync()
    {
        await LibraryService.LoadAsync();
        List<LibraryBook> books = LibraryService.Books;
        int year = DateTime.Now.Year;

        // Books completed this year (uses DateCompleted, set on the Edit page)
        List<LibraryBook> doneThisYear = books
            .Where(b => b.Status == ReadingStatus.Completed && b.DateCompleted?.Year == year)
            .ToList();

        // --- Reading challenge (goal comes from Settings) ---
        int goal = SettingsService.YearlyGoal;
        int done = doneThisYear.Count;
        ChallengeTitle = $"{year} Reading Challenge";
        ChallengeText = $"{done} of {goal} books";
        ChallengeProgress = goal > 0 ? Math.Min(1.0, (double)done / goal) : 0; // cap at 100%
        ChallengeMessage = done >= goal
            ? "Goal reached, well done! 🎉"
            : $"{goal - done} more to reach your goal";

        // --- Books completed each month ---
        int[] counts = new int[12]; // index 0 = January ... 11 = December
        foreach (LibraryBook b in doneThisYear)
            counts[b.DateCompleted!.Value.Month - 1]++;

        int max = counts.Max(); // the biggest month gets a full bar
        var months = new ObservableCollection<MonthStat>();
        for (int i = 0; i < 12; i++)
        {
            months.Add(new MonthStat
            {
                Month = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(i + 1), // "Jan"
                Count = counts[i],
                Fraction = max == 0 ? 0 : (double)counts[i] / max
            });
        }
        MonthlyStats = months;

        // --- Overview ---
        int reading = books.Count(b => b.Status == ReadingStatus.Reading);
        int want = books.Count(b => b.Status == ReadingStatus.WantToRead);
        int completed = books.Count(b => b.Status == ReadingStatus.Completed);
        OverviewText = $"{books.Count} books in library\n" +
                       $"{reading} currently reading · {want} want to read · {completed} completed";
        PagesReadText = $"{books.Sum(b => b.CurrentPage):N0} pages read in total"; // N0 = 1,234 format

        // --- Average rating of completed books ---
        List<LibraryBook> rated = books
            .Where(b => b.Status == ReadingStatus.Completed && b.Rating.HasValue)
            .ToList();
        AverageRatingText = rated.Count == 0
            ? "No rated completed books yet"
            : $"{rated.Average(b => b.Rating!.Value):0.0} ★ average from {rated.Count} book(s)";

        // --- Most-read authors (top 3) ---
        var topAuthors = books
            .Where(b => b.Author != "Unknown author")
            .GroupBy(b => b.Author)                       // group books by author
            .OrderByDescending(g => g.Count())            // most books first
            .ThenBy(g => g.Key)                           // tie -> alphabetical
            .Take(3)
            .Select(g => $"{g.Key} ({g.Count()})");
        TopAuthorsText = books.Count == 0 ? "No books yet" : string.Join("\n", topAuthors);

        // Tell the UI everything changed
        OnPropertyChanged(nameof(ChallengeTitle));
        OnPropertyChanged(nameof(ChallengeText));
        OnPropertyChanged(nameof(ChallengeProgress));
        OnPropertyChanged(nameof(ChallengeMessage));
        OnPropertyChanged(nameof(MonthlyStats));
        OnPropertyChanged(nameof(OverviewText));
        OnPropertyChanged(nameof(PagesReadText));
        OnPropertyChanged(nameof(AverageRatingText));
        OnPropertyChanged(nameof(TopAuthorsText));
    }
}