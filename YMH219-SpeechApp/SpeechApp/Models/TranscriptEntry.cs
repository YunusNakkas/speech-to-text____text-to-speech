namespace SpeechApp.Models;

/// <summary>Zaman damgalı tek bir konuşma tanıma sonucu.</summary>
public sealed record TranscriptEntry(DateTime Time, string Text)
{
    public override string ToString() => $"[{Time:dd.MM.yyyy HH:mm:ss}] {Text}";
}