using ReadingTracker.Services; // lets this file use SettingsService

namespace ReadingTracker.Views;

public partial class SettingsPage : ContentPage
{
    // true while we're filling in the controls, so the change events don't re-save
    private bool _isLoading;

    public SettingsPage()
    {
        InitializeComponent(); 
        LoadSettings();        // show the saved values
    }

    // Puts the saved settings into the controls
    private void LoadSettings()
    {
        _isLoading = true;

        ThemePicker.SelectedItem = SettingsService.Theme;
        GoalStepper.Value = SettingsService.YearlyGoal;
        GoalLabel.Text = $"{SettingsService.YearlyGoal} books"; // $"..." = put a value inside text
        SortPicker.SelectedItem = SettingsService.LibrarySort;

        _isLoading = false;
    }

    // Runs when the user picks a theme
    private void OnThemeChanged(object sender, EventArgs e)
    {
        if (_isLoading || ThemePicker.SelectedItem == null) return; // ignore while loading / nothing picked

        SettingsService.Theme = (string)ThemePicker.SelectedItem; // save it
        SettingsService.ApplyTheme();                             // change the look straight away
    }

    // Runs when the user presses + or - on the stepper
    private void OnGoalChanged(object sender, ValueChangedEventArgs e)
    {
        int goal = (int)e.NewValue;      // Stepper gives a double, so convert to whole number
        GoalLabel.Text = $"{goal} books"; // update the text next to it

        if (_isLoading) return;
        SettingsService.YearlyGoal = goal; // save it
    }

    // Runs when the user picks a sort option
    private void OnSortChanged(object sender, EventArgs e)
    {
        if (_isLoading || SortPicker.SelectedItem == null) return;

        SettingsService.LibrarySort = (string)SortPicker.SelectedItem; // save it
    }
}