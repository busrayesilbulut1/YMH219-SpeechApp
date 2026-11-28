# YMH219 - Speech Uygulaması (Text-to-Speech & Speech-to-Text)

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında C# ve Windows Forms ile geliştirilmiş, `System.Speech` tabanlı çift yönlü ses işleme uygulamasıdır. Kullanıcılar yazdıkları metinleri sistemde yüklü ses sentezleyiciler aracılığıyla sesli olarak dinleyip `.wav` formatında kaydedebilir, aynı zamanda mikrofon üzerinden konuşmalarını gerçek zamanlı olarak metne dönüştürebilir.

- **Öğrenci Adı Soyadı:** Büşra Yeşilbulut
- **Öğrenci Numarası:** 240541094

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `System.Speech.Synthesis` (`SpeechSynthesizer`)
- `System.Speech.Recognition` (`SpeechRecognitionEngine`, `DictationGrammar`)
- NuGet Paketi: `System.Speech`

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `TextToSpeechService.cs` | Yüklü sesleri listeler; metin seslendirme, duraklatma, devam ettirme, durdurma ve `.wav` dosyasına aktarma işlemlerini yönetir. |
| `SpeechToTextService.cs` | Sistemdeki konuşma tanıma dillerini listeler, mikrofondan gelen sesi dikte dilbilgisiyle asenkron olarak metne çevirir. |
| `MainForm.cs` | Sekmeli kullanıcı arayüzünü, hız/ses seviyesi kontrollerini, olay aboneliklerini ve durum çubuğu bildirimlerini yönetir. |

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows işletim sistemi ve .NET 10 SDK veya .NET 10'u destekleyen Visual Studio (ör. Visual Studio 2022/2026, ".NET masaüstü geliştirme" iş yükü ile).

### Visual Studio ile

1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/busrayesilbulut1/YMH219-SpeechApp.git](https://github.com/busrayesilbulut1/YMH219-SpeechApp.git)