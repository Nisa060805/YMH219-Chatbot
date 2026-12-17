# YMH219-Chatbot — LLM ile Sohbet Botu

## Proje Adı ve Kısa Açıklama
Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş bir Windows Forms (C# / .NET) masaüstü sohbet botu uygulamasıdır. Yerel olarak çalışan bir büyük dil modeline (Ollama) bağlanarak konuşma geçmişini (bağlamı) korur ve sohbet mantığını servis sınıfında kapsüller.

## Kullanılan Teknoloji / NuGet Paketleri
- C# / .NET 10.0 (Windows Forms)
- System.Net.Http (HttpClient ile REST API istekleri)
- System.Text.Json (JSON serileştirme / çözümleme)
- LLM Altyapısı: Yerel Ollama API (http://localhost:11434/api/chat)

## Kurulum ve Çalıştırma Adımları
1. Ollama uygulamasını ([https://ollama.com/](https://ollama.com/)) bilgisayarınıza kurun.
2. Terminalde model indirin ve çalıştırın:
   ollama pull llama3.2
   ollama serve
3. Bu depoyu klonlayın:
   git clone [https://github.com/KULLANICI_ADINIZ/YMH219-Chatbot.git](https://github.com/KULLANICI_ADINIZ/YMH219-Chatbot.git)
4. YMH219-Chatbot.csproj dosyasını Visual Studio ile açıp F5 ile çalıştırın.

## Uygulamanın Temel Özellikleri
- Kullanıcı mesaj gönderme ve asenkron yanıt alma (async/await)
- Konuşma geçmişini (List<ChatMessage>) tutarak bağlamı koruma
- Servis sınıfı (ChatService) ile kapsülleme ve hata yönetimi
- Sistem talimatı (ders asistanı rolü)
- Model seçme (llama3.2, mistral, gemma2, qwen2.5)
- Sohbet geçmişini temizleme ve JSON dosyasına kaydetme / okuma

## Ekran Görüntüleri
- ![Ana Ekran](screenshots/ekran1.png)
- ![Sohbet Örneği](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Yerel model yanıt süresi bilgisayar donanımına (RAM/GPU) göre değişebilir.
- İlerleyen sürümlerde streaming (kelime kelime akış) yanıt desteği eklenebilir.

## Öğrenci Bilgileri
- Ad Soyad: Nisa Kırtepe
- Öğrenci Numarası: 250541079
