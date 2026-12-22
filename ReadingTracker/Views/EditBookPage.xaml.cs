using ReadingTracker.Models;
using ReadingTracker.ViewModels;

namespace ReadingTracker.Views;

// Receives the book sent with key "Book"
[QueryProperty(nameof(Book), "Book")]
public partial class EditBookPage : ContentPage
{
    private readonly EditBookViewModel _viewModel = new();
    private bool _loaded;

    // Set by Shell after the constructor, before the page appears
    public LibraryBook? Book { get; set; }

    public EditBookPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded || Book == null) return;

        _viewModel.Load(Book); // fill the controls
        _loaded = true;
    }

    // Save: only go back if it worked; otherwise ErrorMessage shows why
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        bool saved = await _viewModel.SaveAsync();
        if (saved)
            await Shell.Current.GoToAsync(".."); // back to the Library
    }

    // Cancel: just leave. Nothing was changed because we only edit a copy.
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // Lets the user pick an image, copies it into the app's own folder, then shows it
    private async void OnChooseCoverClicked(object sender, EventArgs e)
    {
        try
        {
            var options = new PickOptions
            {
                PickerTitle = "Choose a cover image",
                FileTypes = FilePickerFileType.Images
            };

            FileResult? result = await FilePicker.Default.PickAsync(options);
            if (result == null) return; // user cancelled

            // Only allow JPG/PNG (never trust user files)
            string ext = Path.GetExtension(result.FileName).ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                await DisplayAlertAsync("Unsupported file", "Please choose a JPG or PNG image.", "OK");
                return;
            }

            // Unique name so different books' covers never overwrite each other
            string fileName = $"cover_{Guid.NewGuid()}{ext}";
            string path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            // Copy the picked file into app storage (using = files closed when done)
            using (Stream input = await result.OpenReadAsync())
            using (FileStream output = File.Create(path))
            {
                await input.CopyToAsync(output);
            }

            _viewModel.SetNewCover(fileName); // preview it; saved when Save is pressed
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "Couldn't load that image.", "OK");
        }
    }
}