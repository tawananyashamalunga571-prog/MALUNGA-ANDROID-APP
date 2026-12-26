using System.Text.Json;
using MalungaApp.Engineering.Projects;

namespace MalungaApp.Pages.Projects;

public class ProjectCategoryPage : ContentPage, IQueryAttributable
{
    private string _category = "Project";
    private readonly Entry _nameEntry;
    private readonly Entry _locationEntry;
    private readonly Label _heading;
    private readonly Label _categoryLabel;
    private readonly VerticalStackLayout _savedProjects;

    private static string StorageFile =>
        Path.Combine(FileSystem.AppDataDirectory, "malunga-projects.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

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
            BackgroundColor = Colors.White,
            MaxLength = 100
        };

        _locationEntry = new Entry
        {
            Placeholder = "Enter project location",
            BackgroundColor = Colors.White,
            MaxLength = 160
        };

        _categoryLabel = new Label
        {
            Text = _category,
            FontSize = 15,
            TextColor = Color.FromArgb("#176B4A")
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
                _categoryLabel,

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
            _categoryLabel.Text = _category;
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
            await DisplayAlert("Name required",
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

            var json = JsonSerializer.Serialize(projects, JsonOptions);
            var temporaryFile = StorageFile + ".tmp";

            await File.WriteAllTextAsync(temporaryFile, json);
            File.Move(temporaryFile, StorageFile, true);

            _nameEntry.Text = "";
            _locationEntry.Text = "";

            await LoadProjectsAsync();

            await DisplayAlert("Success",
                "Your project has been saved on this device.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save failed", ex.Message, "OK");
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
                    Text = $"{project.Type} • {project.Location}",
                    FontSize = 13,
                    TextColor = Color.FromArgb("#52645A")
                };

                var openButton = new Button
                {
                    Text = "OPEN",
                    BackgroundColor = Color.FromArgb("#176B4A"),
                    TextColor = Colors.White,
                    CornerRadius = 8,
                    HorizontalOptions = LayoutOptions.Fill
                };

                openButton.Clicked += async (s, e) =>
                {
                    await DisplayAlert(
                        project.Name,
                        $"Category: {project.Type}\nLocation: {project.Location}\nMeasurement: {project.MeasurementUnit}",
                        "CLOSE");
                };

                var deleteButton = new Button
                {
                    Text = "DELETE",
                    BackgroundColor = Color.FromArgb("#FCE8E6"),
                    TextColor = Color.FromArgb("#A12B24"),
                    CornerRadius = 8,
                    HorizontalOptions = LayoutOptions.Fill
                };

                deleteButton.Clicked += async (s, e) =>
                {
                    bool confirm = await DisplayAlert(
                        "Delete project?",
                        $"Delete '{project.Name}' permanently from this device?",
                        "DELETE",
                        "CANCEL");

                    if (!confirm)
                        return;

                    var currentProjects = await ReadProjectsAsync();
                    currentProjects.RemoveAll(p => p.Id == project.Id);

                    var json = JsonSerializer.Serialize(
                        currentProjects, JsonOptions);

                    var temporaryFile = StorageFile + ".tmp";
                    await File.WriteAllTextAsync(temporaryFile, json);
                    File.Move(temporaryFile, StorageFile, true);

                    await LoadProjectsAsync();
                };

                var buttons = new HorizontalStackLayout
                {
                    Spacing = 10,
                    Children = { openButton, deleteButton }
                };

                var card = new Border
                {
                    BackgroundColor = Colors.White,
                    StrokeThickness = 0,
                    Padding = 15,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 8,
                        Children =
                        {
                            new Label
                            {
                                Text = project.Name,
                                FontSize = 17,
                                FontAttributes = FontAttributes.Bold,
                                TextColor = Color.FromArgb("#173D32")
                            },
                            details,
                            buttons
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
            "Buildings" => ConstructionProjectType.ResidentialBuilding,
            "High-rise" => ConstructionProjectType.HighRiseBuilding,
            "Roads" => ConstructionProjectType.Road,
            "Bridges" => ConstructionProjectType.Bridge,
            "Walls & gates" => ConstructionProjectType.BoundaryWall,
            "Drainage" => ConstructionProjectType.Drainage,
            _ => ConstructionProjectType.Other
        };
    }
}
