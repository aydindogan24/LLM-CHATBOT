# 🔑 API Key Kurulum Rehberi

Bu proje public bir repository olduğu için API key'ler kod içinde saklanmaz. API key'inizi nasıl ekleyeceğiniz aşağıda açıklanmıştır.

## Yöntem 1: Uygulama İçi Ayarlar (Önerilen)

1. Uygulamayı çalıştırın
2. **⚙️ Ayarlar** butonuna tıklayın
3. OpenAI API Key'inizi girin
4. **Kaydet** butonuna tıklayın

API key'iniz güvenli bir şekilde kullanıcı ayarlarında saklanır ve GitHub'a yüklenmez.

## Yöntem 2: appsettings.json Dosyası (Gelişmiş)

1. `appsettings.example.json` dosyasını kopyalayın:
   ```bash
   copy appsettings.example.json appsettings.json
   ```

2. `appsettings.json` dosyasını düzenleyin ve API key'inizi ekleyin:
   ```json
   {
     "OpenAI": {
       "ApiKey": "sk-your-actual-api-key-here",
       "ApiUrl": "https://api.openai.com/v1/chat/completions",
       "Model": "gpt-3.5-turbo",
       "MaxTokens": 1000,
       "Temperature": 0.7
     }
   }
   ```

3. **ÖNEMLİ**: `appsettings.json` dosyası `.gitignore` içinde olduğu için GitHub'a yüklenmeyecektir.

## OpenAI API Key Alma

1. [OpenAI Platform](https://platform.openai.com/) adresine gidin
2. Hesap oluşturun veya giriş yapın
3. [API Keys](https://platform.openai.com/api-keys) sayfasına gidin
4. **Create new secret key** butonuna tıklayın
5. Key'inizi kopyalayın (sadece bir kez gösterilir!)

## Güvenlik Notları

⚠️ **ÖNEMLİ GÜVENLİK UYARILARI:**

- ❌ API key'inizi **ASLA** kod içine yazmayın
- ❌ API key'inizi **ASLA** GitHub'a yüklemeyin
- ❌ API key'inizi **ASLA** başkalarıyla paylaşmayın
- ✅ API key'inizi sadece uygulama ayarlarında saklayın
- ✅ API key'inizi düzenli olarak yenileyin
- ✅ Kullanılmayan key'leri silin

## Alternatif API'ler

Bu uygulama OpenAI API formatını kullanır. Aşağıdaki servislerle de çalışabilir:

- **Azure OpenAI Service**: Azure üzerinden OpenAI API
- **OpenRouter**: Çoklu model desteği
- **Local LLM**: Kendi sunucunuzda çalışan modeller

API URL'yi ayarlar menüsünden değiştirebilirsiniz.

## Sorun Giderme

### "API Key ayarlanmamış" hatası
- Ayarlar menüsünden API key'inizi kontrol edin
- API key'in doğru kopyalandığından emin olun

### "API bağlantı hatası" hatası
- İnternet bağlantınızı kontrol edin
- API URL'nin doğru olduğundan emin olun
- API key'inizin aktif olduğundan emin olun

### "Rate limit" hatası
- API kullanım limitinizi kontrol edin
- Biraz bekleyip tekrar deneyin

## Yardım

Sorun yaşıyorsanız:
1. README.md dosyasını kontrol edin
2. GitHub Issues'da sorun arayın
3. Yeni bir issue oluşturun

---

🔒 **Güvenliğiniz bizim için önemlidir!**

