namespace ReadingTracker.Services;

// One place for all app settings, saved with MAUI Preferences

public static class SettingsService
{
    // Keys = the "labels" each setting is saved under
    private const string ThemeKey = "theme";
    private const string GoalKey = "yearly_goal";
    private const string SortKey = "library_sort";

    // A property with get/set: reading it loads from Preferences, assigning it saves.
    // The second value in Get(...) is the default used on first run.
    public static string Theme
    {
        get => Preferences.Default.Get(ThemeKey, "System");
        set => Preferences.Default.Set(ThemeKey, value);
    }

    public static int YearlyGoal
    {
        get => Preferences.Default.Get(GoalKey, 12);
        set => Preferences.Default.Set(GoalKey, value);
    }

    public static string LibrarySort
    {
        get => Preferences.Default.Get(SortKey, "Title");
        set => Preferences.Default.Set(SortKey, value);
    }

    // Applies the saved theme to the whole app
    public static void ApplyTheme()
    {
        if (Application.Current == null) return; // safety check: app not ready yet

        // switch expression: picks a value based on Theme
        Application.Current.UserAppTheme = Theme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified // _ = anything else, i.e. "System" (follow the device)
        };
    }
}