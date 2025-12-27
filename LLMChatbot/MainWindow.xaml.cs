using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LLMChatbot.Models;
using LLMChatbot.Services;

namespace LLMChatbot;

public partial class MainWindow : Window
{
    private readonly LLMService _llmService;
    private readonly List<ChatMessage> _chatHistory;
    private string _apiKey = string.Empty;
    private string _apiUrl = "https://api.openai.com/v1/chat/completions";

    public MainWindow()
    {
        InitializeComponent();
        _llmService = new LLMService();
        _chatHistory = new List<ChatMessage>();
        LoadSettings();
    }

    private void LoadSettings()
    {
        // Ayarları yükle (varsayılan değerler)
        _apiKey = Properties.Settings.Default.ApiKey ?? string.Empty;
        _apiUrl = Properties.Settings.Default.ApiUrl ?? "https://api.openai.com/v1/chat/completions";
        
        if (string.IsNullOrEmpty(_apiKey))
        {
            StatusText.Text = "⚠️ API Key ayarlanmamış. Lütfen ayarlardan API Key girin.";
        }
        else
        {
            StatusText.Text = "✅ Hazır - Mesaj gönderebilirsiniz";
        }
    }

    private async void SendButton_Click(object sender, RoutedEventArgs e)
    {
        await SendMessage();
    }

    private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
        {
            await SendMessage();
        }
    }

    private async System.Threading.Tasks.Task SendMessage()
    {
        string message = MessageTextBox.Text.Trim();
        
        if (string.IsNullOrEmpty(message))
            return;

        if (string.IsNullOrEmpty(_apiKey))
        {
            MessageBox.Show(
                "API Key ayarlanmamış. Lütfen ayarlardan API Key girin.",
                "Uyarı",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        // Kullanıcı mesajını ekle
        AddMessageToChat(message, true);
        MessageTextBox.Clear();
        SendButton.IsEnabled = false;
        StatusText.Text = "⏳ Mesaj gönderiliyor...";

        try
        {
            // Chat history'yi güncelle
            _chatHistory.Add(new ChatMessage { Role = "user", Content = message });

            // LLM'den yanıt al
            string response = await _llmService.GetChatResponseAsync(_apiKey, _apiUrl, _chatHistory);

            // Bot yanıtını ekle
            AddMessageToChat(response, false);
            _chatHistory.Add(new ChatMessage { Role = "assistant", Content = response });

            StatusText.Text = "✅ Mesaj gönderildi";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"❌ Hata: {ex.Message}";
            AddMessageToChat($"Üzgünüm, bir hata oluştu: {ex.Message}", false);
            MessageBox.Show(
                $"Hata: {ex.Message}",
                "Hata",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            SendButton.IsEnabled = true;
            MessageTextBox.Focus();
        }
    }

    private void AddMessageToChat(string message, bool isUser)
    {
        var messageBorder = new Border
        {
            Style = isUser ? (Style)FindResource("UserMessageStyle") : (Style)FindResource("BotMessageStyle")
        };

        var stackPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal
        };

        var icon = new TextBlock
        {
            Text = isUser ? "👤" : "🤖",
            FontSize = 20,
            Margin = new Thickness(0, 0, 10, 0),
            VerticalAlignment = VerticalAlignment.Top
        };

        var textBlock = new TextBlock
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 14,
            Foreground = isUser ? Brushes.White : new SolidColorBrush(Color.FromRgb(51, 51, 51)),
            MaxWidth = 600
        };

        stackPanel.Children.Add(icon);
        stackPanel.Children.Add(textBlock);
        messageBorder.Child = stackPanel;

        ChatPanel.Children.Add(messageBorder);

        // Scroll to bottom
        ChatScrollViewer.ScrollToEnd();
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            "Tüm konuşma geçmişi silinecek. Emin misiniz?",
            "Onay",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            ChatPanel.Children.Clear();
            _chatHistory.Clear();
            
            // Welcome message'ı tekrar ekle
            var welcomeBorder = new Border
            {
                Style = (Style)FindResource("BotMessageStyle")
            };
            var welcomePanel = new StackPanel { Orientation = Orientation.Horizontal };
            welcomePanel.Children.Add(new TextBlock { Text = "👋", FontSize = 20, Margin = new Thickness(0, 0, 10, 0) });
            welcomePanel.Children.Add(new TextBlock
            {
                Text = "Merhaba! Ben AI asistanınızım. Size nasıl yardımcı olabilirim?",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(51, 51, 51)),
                TextWrapping = TextWrapping.Wrap
            });
            welcomeBorder.Child = welcomePanel;
            ChatPanel.Children.Add(welcomeBorder);
            
            StatusText.Text = "✅ Konuşma temizlendi";
        }
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow(_apiKey, _apiUrl);
        if (settingsWindow.ShowDialog() == true)
        {
            _apiKey = settingsWindow.ApiKey;
            _apiUrl = settingsWindow.ApiUrl;
            
            // Ayarları kaydet
            Properties.Settings.Default.ApiKey = _apiKey;
            Properties.Settings.Default.ApiUrl = _apiUrl;
            Properties.Settings.Default.Save();
            
            StatusText.Text = string.IsNullOrEmpty(_apiKey) 
                ? "⚠️ API Key ayarlanmamış" 
                : "✅ Ayarlar kaydedildi";
        }
    }
}
