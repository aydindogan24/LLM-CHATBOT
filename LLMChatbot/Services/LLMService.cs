using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LLMChatbot.Models;

namespace LLMChatbot.Services;

public class LLMService
{
    private readonly HttpClient _httpClient;

    public LLMService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(60);
    }

    public async Task<string> GetChatResponseAsync(string apiKey, string apiUrl, List<ChatMessage> chatHistory)
    {
        if (string.IsNullOrEmpty(apiKey))
            throw new ArgumentException("API Key boş olamaz");

        try
        {
            // OpenAI API formatına uygun mesaj formatı
            var messages = new List<object>();
            foreach (var msg in chatHistory)
            {
                messages.Add(new
                {
                    role = msg.Role,
                    content = msg.Content
                });
            }

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = messages,
                temperature = 0.7,
                max_tokens = 1000
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var response = await _httpClient.PostAsync(apiUrl, content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<OpenAIResponse>(responseContent);

            if (result?.Choices != null && result.Choices.Count > 0)
            {
                return result.Choices[0].Message.Content.Trim();
            }

            throw new Exception("API'den geçerli yanıt alınamadı");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"API bağlantı hatası: {ex.Message}");
        }
        catch (Exception ex)
        {
            throw new Exception($"Hata: {ex.Message}");
        }
    }
}

// OpenAI API Response Models
public class OpenAIResponse
{
    [JsonProperty("choices")]
    public List<Choice> Choices { get; set; } = new();
}

public class Choice
{
    [JsonProperty("message")]
    public Message Message { get; set; } = new();
}

public class Message
{
    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;
}

