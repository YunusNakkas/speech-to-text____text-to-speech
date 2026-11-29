using System.Text.Json;
using Vosk;

namespace SpeechApp.Services.Recognition;

/// <summary>Vosk modeli ile çevrimdışı konuşma çözücü.</summary>
public sealed class VoskSpeechDecoder : ISpeechDecoder
{
    private readonly VoskRecognizer _recognizer;

    public VoskSpeechDecoder(Model model, int sampleRate)
    {
        _recognizer = new VoskRecognizer(model, sampleRate);
    }

    public bool Process(byte[] buffer, int count, out string text)
    {
        bool completed = _recognizer.AcceptWaveform(buffer, count);
        text = completed
            ? ReadField(_recognizer.Result(), "text")
            : ReadField(_recognizer.PartialResult(), "partial");
        return completed;
    }

    public string Flush() => ReadField(_recognizer.FinalResult(), "text");

    public void Dispose() => _recognizer.Dispose();

    private static string ReadField(string json, string field)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty(field, out JsonElement value)
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }
}