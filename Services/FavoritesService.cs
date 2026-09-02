using System.Text.Json;
using SaharaWave.Models;

namespace SaharaWave.Services;

public class FavoritesService
{
    private readonly string _filePath;

    public FavoritesService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "saharaWaveFavorites.json");
    }

    // Load favourites from JSON file
    public List<string> LoadFavorites()
    {
        if (!File.Exists(_filePath))
            return new List<string>();

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch
        {
            return new List<string>(); // fallback if corrupted
        }
    }

    // Save favourites to JSON file
    private void SaveFavorites(List<string> ids)
    {
        var json = JsonSerializer.Serialize(ids, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }

    // Check if a station is favourite
    public bool IsFavorite(string stationUuid)
    {
        return LoadFavorites().Contains(stationUuid);
    }

    // Toggle favourite state
    public void ToggleFavorite(string stationUuid)
    {
        var favs = LoadFavorites();

        if (favs.Contains(stationUuid))
            favs.Remove(stationUuid);
        else
            favs.Add(stationUuid);

        SaveFavorites(favs);
    }

    // return full RadioStation objects
    public List<string> GetFavoriteIds() => LoadFavorites();
}
