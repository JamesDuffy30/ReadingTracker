using Microsoft.Extensions.DependencyInjection;
using ReadingTracker.Services; //Lets the file use settings service

namespace ReadingTracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            SettingsService.ApplyTheme(); //Loads the saved theme on setup
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}