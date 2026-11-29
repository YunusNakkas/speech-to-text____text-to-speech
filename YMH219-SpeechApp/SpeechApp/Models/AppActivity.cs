namespace SpeechApp.Models;

/// <summary>Arayüzde gösterilen aktif işlem.</summary>
public enum AppActivity
{
    Ready,
    PreparingSpeech,
    Speaking,
    SpeechPaused,
    LoadingRecognizer,
    Listening,
    ListeningPaused,
    StoppingRecognizer
}