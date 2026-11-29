namespace SpeechApp.Models;

/// <summary>Seslendirme (Text-to-Speech) servisinin durumu.</summary>
public enum SpeechState
{
    Idle,
    Preparing,
    Speaking,
    Paused
}