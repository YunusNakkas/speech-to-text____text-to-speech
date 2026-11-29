using System.Speech.Synthesis;
using SpeechApp.Models;

namespace SpeechApp.Services.Synthesis;

/// <summary>Klasik Windows (SAPI) seslerini System.Speech üzerinden kullanır.</summary>
public sealed class SapiSpeechProvider : ISpeechSynthesisProvider
{
    public IReadOnlyList<VoiceOption> GetVoices()
    {
        using var synthesizer = new SpeechSynthesizer();
        return synthesizer.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Where(v => v.VoiceInfo?.Name is not null)
            .Select(v => new VoiceOption(v.VoiceInfo!.Name!, v.VoiceInfo.Name!, v.VoiceInfo.Culture?.Name ?? "?", this))
            .ToList();
    }

    public Task<Stream> SynthesizeAsync(string text, VoiceOption voice, int rate, CancellationToken cancellationToken) =>
        Task.Run<Stream>(() =>
        {
            using var synthesizer = new SpeechSynthesizer();
            var output = new MemoryStream();

            synthesizer.SelectVoice(voice.Id);
            synthesizer.Rate = rate;
            synthesizer.SetOutputToWaveStream(output);
            synthesizer.Speak(text);
            synthesizer.SetOutputToNull();

            output.Position = 0;
            return output;
        }, cancellationToken);
}