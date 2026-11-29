using SpeechApp.Models;

namespace SpeechApp.Services.Synthesis;

/// <summary>Metinden WAV sesi üreten altyapıların ortak arayüzü.</summary>
public interface ISpeechSynthesisProvider
{
    IReadOnlyList<VoiceOption> GetVoices();

    /// <param name="rate">-10 (en yavaş) ile 10 (en hızlı) arası konuşma hızı.</param>
    Task<Stream> SynthesizeAsync(string text, VoiceOption voice, int rate, CancellationToken cancellationToken);
}