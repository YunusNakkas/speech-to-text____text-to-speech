using SpeechApp.Services.Synthesis;

namespace SpeechApp.Models;

/// <summary>Listeden seçilebilen bir ses ve o sesi üreten sağlayıcı.</summary>
public sealed record VoiceOption(string Id, string Name, string Language, ISpeechSynthesisProvider Provider)
{
    public override string ToString() => $"{Name} ({Language})";
}