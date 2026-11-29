namespace SpeechApp.Services.Recognition;

/// <summary>16 kHz, 16 bit, mono ses verisini metne çeviren çözücü.</summary>
public interface ISpeechDecoder : IDisposable
{
    /// <summary>Ses verisini işler. Cümle tamamlandıysa true döner ve <paramref name="text"/> kesin sonuçtur.</summary>
    bool Process(byte[] buffer, int count, out string text);

    /// <summary>Bekleyen son sözleri döndürür.</summary>
    string Flush();
}