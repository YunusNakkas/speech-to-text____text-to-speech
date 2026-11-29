using SpeechApp.Models;
using Windows.Media.SpeechSynthesis;

namespace SpeechApp.Services.Synthesis;

/// <summary>Windows 10/11 ile gelen seslerden (ör. Türkçe "Tolga") yararlanır.</summary>
public sealed class OneCoreSpeechProvider : ISpeechSynthesisProvider
{
    public IReadOnlyList<VoiceOption> GetVoices() =>
        SpeechSynthesizer.AllVoices
            .Select(v => new VoiceOption(v.Id, v.DisplayName, v.Language, this))
            .ToList();

    public async Task<Stream> SynthesizeAsync(string text, VoiceOption voice, int rate, CancellationToken cancellationToken)
    {
        using var synthesizer = new SpeechSynthesizer();
        synthesizer.Voice = SpeechSynthesizer.AllVoices.First(v => v.Id == voice.Id);
        synthesizer.Options.SpeakingRate = ToSpeakingRate(rate);

        using SpeechSynthesisStream source =
            await synthesizer.SynthesizeTextToStreamAsync(text).AsTask(cancellationToken);
        using Stream input = source.AsStreamForRead();

        var output = new MemoryStream();
        await input.CopyToAsync(output, cancellationToken);
        output.Position = 0;
        return output;
    }

    // -10 -> 0,5 kat, 0 -> normal, 10 -> 2 kat hız.
    private static double ToSpeakingRate(int rate) => Math.Pow(2, rate / 10.0);
}