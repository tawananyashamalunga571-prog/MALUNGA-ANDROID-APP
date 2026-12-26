using System.Text.Json;
using MalungaApp.Engineering.Projects;

namespace MalungaApp.Pages.Projects;

public class ProjectCategoryPage : ContentPage, IQueryAttributable
{
    private string _category = "Project";
    private readonly Entry _nameEntry;
    private readonly Entry _locationEntry;
    private readonly Label _heading;
    private readonly VerticalStackLayout _savedProjects;

    private static string StorageFile =>
        Path.Combine(FileSystem.AppDataDirectory, "malunga-projects.json");

    public ProjectCategoryPage()
    {
        Title = "Projects";
        BackgroundColor = Color.FromArgb("#F4F6F4");

        _heading = new Label
        {
            Text = "Create project",
            FontSize = 25,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#173D32")
        };

        _nameEntry = new Entry
        {
            Placeholder = "Enter project name",
            BackgroundColor = Colors.White
        };

        _locationEntry = new Entry
        {
            Placeholder = "Enter project location",
            BackgroundColor = Colors.White
        };

        var saveButton = new Button
        {
            Text = "SAVE PROJECT",
            BackgroundColor = Color.FromArgb("#176B4A"),
            TextColor = Colors.White,
            CornerRadius = 12,
            HeightRequest = 52,
            FontAttributes = FontAttributes.Bold
        };

        saveButton.Clicked += OnSaveClicked;

        _savedProjects = new VerticalStackLayout
        {
            Spacing = 12
        };

        var layout = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 16,
            Children =
            {
                _heading,

                new Label
                {
                    Text = "PROJECT NAME",
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#52645A")
                },
                _nameEntry,

                new Label
                {
                    Text = "PROJECT LOCATION",
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#52645A")
                },
                _locationEntry,

                new Label
                {
                    Text = "PROJECT CATEGORY",
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#52645A")
                },

                new Label
                {
                    Text = "Selected category",
                    FontSize = 15,
                    TextColor = Color.FromArgb("#176B4A")
                },

                saveButton,

                new BoxView
                {
                    HeightRequest = 1,
                    Color = Color.FromArgb("#DCE4DE"),
                    Margin = new Thickness(0, 12)
                },

                new Label
                {
                    Text = "SAVED PROJECTS",
                    FontSize = 19,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb("#173D32")
                },

                _savedProjects
            }
        };

        Content = new ScrollView { Content = layout };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("category", out var value))
        {
            _category = value?.ToString() ?? "Project";
            Title = _category;
            _heading.Text = $"Create {_category} project";
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProjectsAsync();
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var name = _nameEntry.Text?.Trim();
        var location = _locationEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Project name required",
                "Please enter a project name.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(location))
        {
            await DisplayAlert("Location required",
                "Please enter the project location.", "OK");
            return;
        }

        try
        {
            var projects = await ReadProjectsAsync();

            var project = new ConstructionProject(
                Guid.NewGuid().ToString(),
                name,
                GetProjectType(_category),
                location
            );

            projects.Add(project);

            var json = JsonSerializer.Serialize(projects);
            await File.WriteAllTextAsync(StorageFile, json);

            _nameEntry.Text = "";
            _locationEntry.Text = "";

            await LoadProjectsAsync();

            await DisplayAlert("Success",
                "Your project has been saved on this device.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save failed",
                ex.Message, "OK");
        }
    }

    private async Task LoadProjectsAsync()
    {
        try
        {
            var projects = await ReadProjectsAsync();
            _savedProjects.Children.Clear();

            if (projects.Count == 0)
            {
                _savedProjects.Children.Add(new Label
                {
                    Text = "No saved projects yet.",
                    TextColor = Color.FromArgb("#718078"),
                    FontSize = 14
                });

                return;
            }

            foreach (var project in projects)
            {
                var details = new Label
                {
                    Text = $"{project.Type}  •  {project.Location}",
                    FontSize = 13,
                    TextColor = Color.FromArgb("#52645A")
                };

                var card = new Border
                {
                    BackgroundColor = Colors.White,
                    StrokeThickness = 0,
                    Padding = 15,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 6,
                        Children =
                        {
                            new Label
                            {
                                Text = project.Name,
                                FontSize = 17,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = Color.FromArgb("#173D32")
                            },
                            details
                        }
                    }
                };

                _savedProjects.Children.Add(card);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Loading failed", ex.Message, "OK");
        }
    }

    private static async Task<List<ConstructionProject>> ReadProjectsAsync()
    {
        if (!File.Exists(StorageFile))
            return new List<ConstructionProject>();

        var json = await File.ReadAllTextAsync(StorageFile);

        return JsonSerializer.Deserialize<List<ConstructionProject>>(json)
            ?? new List<ConstructionProject>();
    }

    private static ConstructionProjectType GetProjectType(string category)
    {
        return category switch
        {
            "High-rise" => ConstructionProjectType.HighRiseBuilding,
            "Roads" => ConstructionProjectType.Road,
            "Bridges" => ConstructionProjectType.Bridge,
            "Walls & gates" => ConstructionProjectType.BoundaryWall,
            "Drainage" => ConstructionProjectType.Drainage,
            _ => ConstructionProjectType.Other
        };
    }
}
