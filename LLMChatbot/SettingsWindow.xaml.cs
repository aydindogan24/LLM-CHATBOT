using System.Windows;

namespace LLMChatbot;

public partial class SettingsWindow : Window
{
    public string ApiKey { get; private set; } = string.Empty;
    public string ApiUrl { get; private set; } = string.Empty;

    public SettingsWindow(string currentApiKey, string currentApiUrl)
    {
        InitializeComponent();
        ApiKeyPasswordBox.Password = currentApiKey;
        ApiUrlTextBox.Text = currentApiUrl;
        ApiUrl = currentApiUrl;
    }

    private void ApiKeyPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        ApiKey = ApiKeyPasswordBox.Password;
        UpdateSaveButton();
    }

    private void ApiUrlTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        ApiUrl = ApiUrlTextBox.Text;
        UpdateSaveButton();
    }

    private void UpdateSaveButton()
    {
        SaveButton.IsEnabled = !string.IsNullOrWhiteSpace(ApiKey) && !string.IsNullOrWhiteSpace(ApiUrl);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

