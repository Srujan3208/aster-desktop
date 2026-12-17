using System.Windows;
using MessageBox = System.Windows.MessageBox;
using Aster.Desktop.Services;

namespace Aster.Desktop;

public partial class SettingsWindow : Window
{
    private readonly SettingsService _settings;
    public SettingsWindow(SettingsService settings)
    {
        InitializeComponent();
        _settings = settings;
        var current = settings.Load();
        BaseUrlBox.Text = current.BaseUrl;
        ModelBox.Text = current.Model;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!Uri.TryCreate(BaseUrlBox.Text.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)) ||
            !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
        {
            MessageBox.Show(this, "Enter a valid HTTPS endpoint (localhost is allowed for development).",
                "Invalid endpoint", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(ModelBox.Text))
        {
            MessageBox.Show(this, "Enter a model name.", "Missing model", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _settings.Save(BaseUrlBox.Text, ModelBox.Text, ApiKeyBox.Password);
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
