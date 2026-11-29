namespace SpeechApp.Models;

/// <summary>Bilgisayara bağlı bir ses giriş aygıtı.</summary>
public sealed record MicrophoneDevice(int Number, string Name)
{
    public override string ToString() => Name;
}