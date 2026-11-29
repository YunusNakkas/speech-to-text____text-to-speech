# YMH219 SpeechApp — Speech-to-Text / Text-to-Speech

Ses ve metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulamasıdır. Yazılan metni sesli okur, mikrofondan alınan Türkçe konuşmayı metne çevirir. İnternet bağlantısı olmadan çalışır; ses verisi bilgisayar dışına gönderilmez.

| | |
|---|---|
| **Ders** | Nesne Tabanlı Programlama (YMH 219) |
| **Öğrenci** | Yunus Emre Nakkaş |
| **Öğrenci no** | 250542021

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms, Visual Studio 2026

| NuGet paketi / API | Sürüm | Kullanım amacı |
|---|---|---|
| Windows.Media.SpeechSynthesis | Windows API'si | Türkçe dahil Windows sesleriyle okuma |
| System.Speech | 11.0.0 | Klasik SAPI sesleri |
| Vosk | 0.3.38 | Çevrimdışı konuşma tanıma |
| NAudio | 3.3.0 | Ses çalma ve mikrofondan kayıt |

Konuşma modeli: [vosk-model-small-tr-0.3](https://alphacephei.com/vosk/models). Model `SpeechApp/SpeechModels` klasöründedir, ayrıca indirmek gerekmez.

## Kurulum ve çalıştırma

Gereksinimler: 64 bit Windows 10 (2004) veya üzeri, .NET 10 SDK, "Masaüstü geliştirme (.NET)" iş yükü kurulu Visual Studio.

1. Depoyu indirin.
2. `SpeechApp.sln` dosyasını Visual Studio ile açın. NuGet paketleri otomatik geri yüklenir.
3. **F5** ile çalıştırın.

Komut satırından:

```
dotnet run --project SpeechApp
```

## Temel özellikler

**Text-to-Speech**
- Başlat, Duraklat / Devam Et, Durdur ve Temizle
- Ses seçimi, konuşma hızı ve ses düzeyi ayarı

**Speech-to-Text**
- Başlat, Duraklat / Devam Et, Durdur ve Temizle
- Mikrofon seçimi, ses düzeyi göstergesi ve konuşurken anlık sonuç
- Sonuçları zaman damgasıyla listeleme
- Metni `.txt` dosyasına kaydetme veya okuma alanına aktarma

**Geri bildirim ve hata kontrolü**
- Üstteki renkli şerit aktif işlemi gösterir.
- O anda kullanılamayacak butonlar pasifleşir.
- Boş metin, mikrofon yokluğu, mikrofonun çıkarılması, ses gelmemesi, eksik model ve dosya yazma hatalarında anlaşılır mesaj verilir.

## Ekran görüntüleri

### Ana ekran
![Ana ekran](docs/01-ana-ekran.png)

### Metin okunurken
![Metin okuma](docs/02-metin-okuma.png)

### Mikrofon dinlenirken
![Konuşma tanıma](docs/03-konusma-tanima.png)

## Proje yapısı

```
SpeechApp.sln
SpeechApp/
├─ Program.cs                     Giriş noktası, genel hata yakalama
├─ MainForm.cs / .Designer.cs     Arayüz ve olaylar
├─ Models/                        Veri sınıfları ve durum enum'ları
├─ Services/
│  ├─ SpeechServiceException.cs   Kullanıcıya gösterilebilir hata
│  ├─ TranscriptFileWriter.cs     .txt kaydı
│  ├─ Synthesis/                  Text-to-Speech
│  └─ Recognition/                Speech-to-Text
└─ SpeechModels/                  Türkçe Vosk modeli
docs/                             Ekran görüntüleri
```

### Nesne tabanlı tasarım

- **Arayüz ve çok biçimlilik:** `ISpeechSynthesisProvider` arayüzünü `OneCoreSpeechProvider` ve `SapiSpeechProvider` uygular. `TextToSpeechService` hangi altyapıyla çalıştığını bilmez.
- **Soyutlama:** `SpeechRecognitionService`, Vosk yerine `ISpeechDecoder` arayüzüne bağlıdır.
- **Kapsülleme:** Durumlar (`State`) yalnızca servis içinden değişir; form, olaylar ile bilgilendirilir.
- **Kaynak yönetimi:** Mikrofon, ses çalıcı ve model `IDisposable` ile serbest bırakılır.

## Bilinen sınırlamalar / geliştirme notları

- Konuşma tanıma yalnızca Türkçedir. Küçük model kullanıldığı için gürültülü ortamda ve özel isimlerde hata yapabilir.
- Sonuçlarda noktalama ve büyük harf bulunmaz.
- Ses seçenekleri Windows'ta yüklü seslerle sınırlıdır. Yeni ses: Ayarlar > Zaman ve dil > Konuşma.
- Hoparlör sesi mikrofondan tanınmasın diye okuma ve dinleme aynı anda çalışmaz.
- Vosk'un Türkçe karakterli klasör yollarında sorun yaşamaması için model göreli yol ile yüklenir.
- Windows'un yerleşik konuşma tanıyıcısı (System.Speech) Türkçeyi desteklemediği için Vosk seçilmiştir.
