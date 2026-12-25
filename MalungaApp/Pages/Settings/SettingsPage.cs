namespace MalungaApp.Pages.Settings;

public class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        Title = "Settings";
        BackgroundColor = Color.FromArgb("#F4F6F4");

        var heading = new Label
        {
            Text = "MALUNGA BUILD SETTINGS",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#173D32")
        };

        var description = new Label
        {
            Text = "Manage your app preferences and information.",
            FontSize = 13,
            TextColor = Color.FromArgb("#718078")
        };

        var layout = new VerticalStackLayout
        {
            Padding = new Thickness(20, 25),
            Spacing = 14
        };

        layout.Add(heading);
        layout.Add(description);

        AddSetting(layout, "Language", "English and international languages", async () =>
        {
            var choice = await DisplayActionSheet(
                "App language",
                "Cancel",
                null,
                "English (available)",
                "French (planned)",
                "Portuguese (planned)",
                "Ndebele (planned)",
                "Afrikaans (planned)",
                "Spanish (planned)",
                "Arabic (planned)",
                "Simplified Chinese (planned)");

            if (choice == "English (available)")
            {
                await DisplayAlert("Language",
                    "English is currently the available app language.",
                    "OK");
            }
            else if (!string.IsNullOrEmpty(choice) && choice != "Cancel")
            {
                await DisplayAlert("Coming soon",
                    $"{choice.Replace(" (planned)", "")} translation is planned but is not available yet.",
                    "OK");
            }
        });

        AddSetting(layout, "Premium", "Advanced tools and features", async () =>
        {
            await DisplayAlert("MALUNGA BUILD Premium",
                "Premium features are being developed. No payment or subscription is currently available.",
                "OK");
        });

        AddSetting(layout, "About", "About MALUNGA BUILD", async () =>
        {
            await DisplayAlert("About MALUNGA BUILD",
                "A construction measurement and estimating workspace.\n\nVersion 1.0",
                "OK");
        });

        AddSetting(layout, "Privacy", "Your data and privacy", async () =>
        {
            await DisplayAlert("Privacy",
                "Privacy information will be published before any online data collection is introduced.",
                "OK");
        });

        AddSetting(layout, "Help & Support", "Help using the app", async () =>
        {
            await DisplayAlert("Help & Support",
                "Help documentation is being developed. Please check back in a future version.",
                "OK");
        });

        AddSetting(layout, "Terms & Licences", "App terms and third-party licences", async () =>
        {
            await DisplayAlert("Terms & Licences",
                "Terms and third-party licence information will be provided before public release.",
                "OK");
        });

        Content = new ScrollView { Content = layout };
    }

    private static void AddSetting(
        VerticalStackLayout layout,
        string title,
        string subtitle,
        Func<Task> action)
    {
        var button = new Button
        {
            Text = $"{title}\n{subtitle}",
            FontSize = 15,
            TextColor = Color.FromArgb("#173D32"),
            BackgroundColor = Colors.White,
            BorderColor = Color.FromArgb("#E1E8E2"),
            BorderWidth = 1,
            CornerRadius = 14,
            Padding = new Thickness(16, 14),
            HorizontalOptions = LayoutOptions.Fill
        };

        button.Clicked += async (sender, args) => await action();
        layout.Add(button);
    }
}
