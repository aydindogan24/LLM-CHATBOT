# 🤖 LLM Chatbot

OpenAI API kullanan modern bir chatbot uygulaması. WPF ile geliştirilmiş, kullanıcı dostu arayüze sahip AI asistan.

## Özellikler

- 💬 **Modern Chat Arayüzü**: Kullanıcı ve bot mesajları için farklı stiller
- 🔄 **Konuşma Geçmişi**: Tüm konuşmalar otomatik olarak saklanır
- ⚙️ **Ayarlar**: API Key ve API URL yönetimi
- 🗑️ **Temizleme**: Konuşma geçmişini temizleme özelliği
- 📤 **Kolay Mesajlaşma**: Enter (Ctrl+Enter) ile hızlı gönderim
- 🎨 **Modern UI**: Temiz ve kullanıcı dostu arayüz

## Gereksinimler

- .NET 8.0 SDK veya üzeri
- Windows işletim sistemi
- OpenAI API Key (veya uyumlu bir LLM API)

## Kurulum

1. Projeyi klonlayın:
   ```bash
   git clone <repository-url>
   cd LLMChatbot
   ```

2. Projeyi derleyin:
   ```bash
   cd LLMChatbot
   dotnet restore
   dotnet build
   ```

3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```

## Kullanım

### İlk Kurulum

1. Uygulamayı başlatın
2. **⚙️ Ayarlar** butonuna tıklayın
3. OpenAI API Key'inizi girin:
   - API Key'i [OpenAI Platform](https://platform.openai.com/api-keys) adresinden alabilirsiniz
4. API URL'yi ayarlayın (varsayılan: `https://api.openai.com/v1/chat/completions`)
5. **Kaydet** butonuna tıklayın

> 📖 **Detaylı API kurulum rehberi için [API_SETUP.md](API_SETUP.md) dosyasına bakın.**

### Mesaj Gönderme

1. Alt kısımdaki metin kutusuna mesajınızı yazın
2. **📤 Gönder** butonuna tıklayın veya **Ctrl+Enter** tuşlarına basın
3. AI asistanınızın yanıtını bekleyin

### Diğer Özellikler

- **🗑️ Temizle**: Tüm konuşma geçmişini siler
- **⚙️ Ayarlar**: API ayarlarını değiştirir

## API Desteği

Bu uygulama OpenAI API formatını kullanır. Aşağıdaki API'lerle uyumludur:

- OpenAI API (GPT-3.5, GPT-4)
- Azure OpenAI Service
- OpenAI uyumlu diğer API'ler

### API Key Alma

1. [OpenAI Platform](https://platform.openai.com/) adresine gidin
2. Hesap oluşturun veya giriş yapın
3. API Keys bölümünden yeni bir key oluşturun
4. Key'i kopyalayıp uygulama ayarlarına yapıştırın

## Proje Yapısı

```
LLMChatbot/
├── Services/
│   └── LLMService.cs              # LLM API entegrasyonu
├── Models/
│   └── ChatMessage.cs             # Mesaj modeli
├── Properties/
│   ├── Settings.settings          # Ayarlar dosyası
│   └── Settings.Designer.cs        # Ayarlar designer
├── MainWindow.xaml                 # Ana arayüz
├── MainWindow.xaml.cs              # Ana pencere kodları
├── SettingsWindow.xaml             # Ayarlar penceresi
└── SettingsWindow.xaml.cs         # Ayarlar penceresi kodları
```

## Teknolojiler

- **.NET 8.0**: Modern C# framework
- **WPF**: Windows Presentation Foundation
- **OpenAI API**: Büyük dil modeli entegrasyonu
- **Newtonsoft.Json**: JSON işleme

## Özelleştirme

### Model Değiştirme

`LLMService.cs` dosyasında model adını değiştirebilirsiniz:

```csharp
var requestBody = new
{
    model = "gpt-4", // veya "gpt-3.5-turbo"
    messages = messages,
    temperature = 0.7,
    max_tokens = 1000
};
```

### API Parametreleri

- **temperature**: 0.0-2.0 arası (yaratıcılık seviyesi)
- **max_tokens**: Maksimum token sayısı

## Güvenlik

⚠️ **ÖNEMLİ**: Bu proje public bir repository'dir. API key'leriniz kod içinde saklanmaz.

- ✅ API key'leriniz uygulama ayarlarında güvenli bir şekilde saklanır
- ✅ API key'ler GitHub'a yüklenmez (`.gitignore` ile korunur)
- ❌ API key'lerinizi kod içine yazmayın
- ❌ API key'lerinizi başkalarıyla paylaşmayın

Detaylı güvenlik bilgileri için [API_SETUP.md](API_SETUP.md) dosyasına bakın.

## Notlar

- API Key'inizi güvenli tutun, başkalarıyla paylaşmayın
- API kullanımı ücretlidir, OpenAI fiyatlandırmasına dikkat edin
- İnternet bağlantısı gereklidir
- Büyük mesajlar için API limitlerine dikkat edin

## Lisans

Bu proje eğitim amaçlıdır.

## Katkıda Bulunma

Katkılarınızı bekliyoruz! Lütfen pull request gönderin.

---

🤖 **LLM Chatbot - AI Asistanınız**

