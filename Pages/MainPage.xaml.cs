using SaharaWave.Models;
using SaharaWave.PageModels;

namespace SaharaWave.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}