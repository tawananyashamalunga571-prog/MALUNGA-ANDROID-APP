namespace MalungaApp.Pages.Projects;

public class ProjectCategoryPage : ContentPage, IQueryAttributable
{
    private readonly Label _heading;
    private readonly Label _description;

    public ProjectCategoryPage()
    {
        Title = "Project";
        BackgroundColor = Color.FromArgb("#F4F6F4");

        _heading = new Label
        {
            Text = "Project category",
            FontSize = 25,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#173D32")
        };

        _description = new Label
        {
            Text = "Project information",
            FontSize = 14,
            TextColor = Color.FromArgb("#52645A")
        };

        var status = new Border
        {
            BackgroundColor = Color.FromArgb("#E7EEE9"),
            StrokeThickness = 0,
            Padding = 18,
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    new Label
                    {
                        Text = "DEVELOPMENT STATUS",
                        FontSize = 11,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#173D32")
                    },
                    new Label
                    {
                        Text = "This project module is being developed. Measurement tools and quantity calculations will be added after testing and verification.",
                        FontSize = 13,
                        TextColor = Color.FromArgb("#40564A")
                    }
                }
            }
        };

        var note = new Label
        {
            Text = "MALUNGA BUILD supports project measurement, quantity estimation and documentation. It does not replace qualified structural design, safety verification or construction approval.",
            FontSize = 12,
            TextColor = Color.FromArgb("#718078")
        };

        var layout = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 20,
            Children =
            {
                _heading,
                _description,
                status,
                note
            }
        };

        Content = new ScrollView { Content = layout };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("category", out var value))
        {
            var category = value?.ToString() ?? "Project";

            Title = category;
            _heading.Text = category;
            _description.Text = GetDescription(category);
        }
    }

    private static string GetDescription(string category)
    {
        return category switch
        {
            "Buildings" =>
                "Residential and commercial construction projects, including building measurements and material quantities.",

            "High-rise" =>
                "Multi-storey construction projects. Specialist engineering verification is essential.",

            "Roads" =>
                "Road construction, earthworks, pavement measurements and quantity documentation.",

            "Bridges" =>
                "Bridge project measurements and quantity documentation. Structural design requires qualified professionals.",

            "Walls & gates" =>
                "Boundary walls, fences, gates and related construction measurements.",

            "Drainage" =>
                "Drainage systems, culverts and water-management project measurements.",

            _ =>
                "Construction project measurements and quantity documentation."
        };
    }
}
