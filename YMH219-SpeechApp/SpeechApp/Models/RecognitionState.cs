namespace SpeechApp.Models;

/// <summary>Konuşma tanıma (Speech-to-Text) servisinin durumu.</summary>
public enum RecognitionState
{
    Idle,
    Loading,
    Listening,
    Paused,
    Stopping
}