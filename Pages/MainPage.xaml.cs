using SaharaWave.Models;
using SaharaWave.Services;
using SaharaWave.ViewModels;

namespace SaharaWave.Pages;

public partial class MainPage : ContentPage
{
    private MainViewModel _vm;

    public MainPage()
    {
        InitializeComponent();
        _vm = BindingContext as MainViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _vm.UseGridFavorites =
        Preferences.Get("UseGridFavorites", false);

        _vm.IsLoading = true;

        try
        {
            await _vm.LoadFavoritesAsync();
        }
        finally
        {
            _vm.IsLoading = false;
        }

        
    }

    // Play/Run Station on PlayerPage
    private async void OnPlayClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is RadioStation station)
        {
            var audio = App.Services.GetService<AudioService>();
            await Navigation.PushAsync(new PlayerPage(station, audio));
        }
    }

    // SearchPage
    private async void OnSearchClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("SearchPage");
    }

    // Page loading message
    public bool ShowListFavorites =>
        !_vm.IsLoading && !_vm.UseGridFavorites;

    public bool ShowGridFavorites =>
        !_vm.IsLoading && _vm.UseGridFavorites;

}
