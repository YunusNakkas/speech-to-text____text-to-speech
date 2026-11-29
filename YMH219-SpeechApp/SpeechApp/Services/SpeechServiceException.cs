namespace SpeechApp.Services;

/// <summary>Mesajı doğrudan kullanıcıya gösterilebilecek konuşma servisi hatası.</summary>
public sealed class SpeechServiceException : Exception
{
    public SpeechServiceException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}