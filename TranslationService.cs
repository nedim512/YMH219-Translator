using System.Text;
using System.Text.Json;

namespace Translator;

internal sealed class TranslationService(HttpClient client)
{
    public const int MaxInputBytes = 500;

    public async Task<string> TranslateAsync(string source, string target, string input,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Çevrilecek metni girin.");
        if (source == target)
            throw new ArgumentException("Kaynak ve hedef dilleri farklı seçin.");
        if (Encoding.UTF8.GetByteCount(input) > MaxInputBytes)
            throw new ArgumentException("MyMemory tek istekte en fazla 500 bayt kabul eder.");

        string pair = Uri.EscapeDataString($"{source}|{target}");
        string encoded = Uri.EscapeDataString(input);
        using var response = await client.GetAsync(
            $"https://api.mymemory.translated.net/get?q={encoded}&langpair={pair}", cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = document.RootElement;

        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("responseStatus", out var status) ||
            status.ToString() != "200")
            throw new InvalidDataException("Çeviri servisi isteği tamamlayamadı. Servis kotasını veya dil seçimini kontrol edin.");

        if (!root.TryGetProperty("responseData", out var data) ||
            data.ValueKind != JsonValueKind.Object ||
            !data.TryGetProperty("translatedText", out var translated) ||
            translated.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(translated.GetString()))
            throw new InvalidDataException("Çeviri servisi kullanılabilir bir sonuç döndürmedi.");

        return System.Net.WebUtility.HtmlDecode(translated.GetString())!;
    }
}
