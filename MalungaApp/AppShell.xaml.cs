using MalungaApp.Pages.Settings;
using MalungaApp.Pages.Projects;

namespace MalungaApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(SettingsPage),
            typeof(SettingsPage));

        Routing.RegisterRoute(
            nameof(ProjectCategoryPage),
            typeof(ProjectCategoryPage));
    }
}
