using System.Net.Http.Json;

namespace SaharaWave.Pages;

public partial class SearchPage : ContentPage
{
    private readonly HttpClient _http = new HttpClient
    {
        BaseAddress = new Uri("https://de1.api.radio-browser.info")
    };

    public SearchPage()
    {
        InitializeComponent();
    }

    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            StationsList.ItemsSource = null;
            return;
        }

        var query = e.NewTextValue.Trim();

        try
        {
            var stations = await _http.GetFromJsonAsync<List<RadioStation>>(
                $"/json/stations/search?name={Uri.EscapeDataString(query)}");

            StationsList.ItemsSource = stations;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnStationSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is RadioStation station)
        {
            await DisplayAlertAsync("Selected", station.url_resolved, "OK");
        }
    }

}

public class RadioStation
{
    public string? name { get; set; }
    public string? url_resolved { get; set; }
}
