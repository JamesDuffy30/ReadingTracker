using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReadingTracker.Services;

// Saves and loads data as JSON files in the app's data folder
public static class StorageService
{
    
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    // Builds the full path, \LocalState\library.json
    private static string GetPath(string fileName) =>
        Path.Combine(FileSystem.AppDataDirectory, fileName);

    // Saves data to a file. Returns true if it worked, false if it failed.
    public static async Task<bool> SaveAsync<T>(string fileName, T data)
    {
        try
        {
            string json = JsonSerializer.Serialize(data, Options);  // object -> JSON text
            await File.WriteAllTextAsync(GetPath(fileName), json);   // write to disk
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Save failed: {ex.Message}"); // shows in VS Output window
            return false;
        }
    }

    // Loads data from a file. Returns defaultValue if the file is missing or damaged.
    public static async Task<T> LoadAsync<T>(string fileName, T defaultValue)
    {
        string path = GetPath(fileName);

        if (!File.Exists(path))
            return defaultValue; // first run: nothing saved yet

        try
        {
            string json = await File.ReadAllTextAsync(path);       // read from disk
            T? data = JsonSerializer.Deserialize<T>(json, Options); // JSON text -> object
            return data ?? defaultValue;                            // ?? = "if null, use this instead"
        }
        catch (Exception ex) // e.g. file is damaged / not valid JSON
        {
            Debug.WriteLine($"Load failed: {ex.Message}");
            return defaultValue;
        }
    }
}