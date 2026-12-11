# Çok Dilli Sözlük ve Çeviri

YMH219 Nesne Tabanlı Programlama dersi için hazırlanan masaüstü çeviri uygulaması. Türkçe, İngilizce, Almanca, Fransızca ve İspanyolca arasında metin çevirir.

Öğrenci **Nesim İsa** · **250541621**

## Teknolojiler

- C# ve .NET 8 Windows Forms
- `HttpClient` ile asenkron HTTP isteği, `System.Text.Json` ile yanıt çözümleme
- Anahtarsız [MyMemory API](https://mymemory.translated.net/doc/spec.php). Ek NuGet paketi gerekmez.

## Kurulum ve çalıştırma

Windows, Git ve [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) gerekir. Visual Studio kullanıyorsanız **.NET masaüstü geliştirme** iş yükünü kurun.

```powershell
git clone https://github.com/nedim512/YMH219-Translator.git
cd YMH219-Translator
dotnet build -c Release
dotnet run --project Translator.csproj
```

Kaynak ZIP dosyasını kullanıyorsanız arşivi açın ve son iki komutu `Translator.csproj` dosyasının bulunduğu klasörde çalıştırın. Visual Studio'da `Translator.csproj` dosyasını açıp **F5** tuşuna da basabilirsiniz.

## Kullanım

1. Kaynak ve hedef dilleri seçip sol alana metni yazın.
2. **Çevir** düğmesine basın. Sonuç sağ alanda gösterilir.
3. İstek sürerken **İptal** düğmesini kullanabilir veya pencereyi yeniden boyutlandırabilirsiniz.

`TranslationService` girdi denetimini, API çağrısını ve yanıt çözümlemeyi üstlenir. `TranslationForm` form kontrollerini ve kullanıcı geri bildirimini yönetir. `Program` servis bağımlılıklarını kurar.

## Ekran görüntüleri

Windows üzerinde doğrulama sırasında kaydedilecek iki gerçek görüntü:

1. Türkçeden İngilizceye başarılı çeviri. Örnek metin olarak **Merhaba dünya** kullanılabilir.
2. Ağ bağlantısı kapalıyken aynı çeviri isteğinin ardından gösterilen hata ve açık kalan pencere.

Bu sürümde ekran görüntüleri henüz eklenmedi.

## Doğrulama ve sınırlamalar

- .NET 8 ile Release derlemesi sıfır hata ve uyarıyla tamamlandı.
- Canlı serviste **Merhaba dünya → Hello world** ve **Good morning → Günaydın** doğrulandı.
- Servis sınıfında boş metin, aynı dil, 500 bayt sınırı, iptal, simüle edilen bağlantı hatası, HTTP 503, bozuk JSON ve servis kotası hatası denendi.
- Windows arayüzü ve çevrimdışı hata mesajının penceredeki görünümü Windows'ta doğrulanmayı bekliyor.
- Çeviri internet bağlantısı gerektirir. MyMemory bir istek için 500 UTF-8 bayt kabul eder ve günlük kota uygular. Metin çeviri hizmetine gönderilir. Örneklerde kişisel veya gizli metin kullanmayın.
