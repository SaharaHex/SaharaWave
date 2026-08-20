using Microsoft.Extensions.DependencyInjection;

namespace SaharaWave
{
    public partial class App : Application
    {
        // Global DI service provider
        public static IServiceProvider Services { get; set; }

        public App()
        {
            InitializeComponent();

            var savedTheme = Preferences.Get("AppTheme", "Light");

            Application.Current.UserAppTheme = savedTheme switch
            {
                "Dark" => AppTheme.Dark,
                "Light" => AppTheme.Light,
                "System" => AppTheme.Unspecified,
                _ => AppTheme.Light
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}