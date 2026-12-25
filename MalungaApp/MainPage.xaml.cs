using MalungaApp.Pages.Settings;
using MalungaApp.Pages.Projects;

namespace MalungaApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async Task OpenProject(string category)
    {
        await Shell.Current.GoToAsync(
            nameof(ProjectCategoryPage),
            new Dictionary<string, object>
            {
                ["category"] = category
            });
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }

    private async void OnBuildingsTapped(object sender, TappedEventArgs e)
        => await OpenProject("Buildings");

    private async void OnHighRiseTapped(object sender, TappedEventArgs e)
        => await OpenProject("High-rise");

    private async void OnRoadsTapped(object sender, TappedEventArgs e)
        => await OpenProject("Roads");

    private async void OnBridgesTapped(object sender, TappedEventArgs e)
        => await OpenProject("Bridges");

    private async void OnWallsTapped(object sender, TappedEventArgs e)
        => await OpenProject("Walls & gates");

    private async void OnDrainageTapped(object sender, TappedEventArgs e)
        => await OpenProject("Drainage");
}
