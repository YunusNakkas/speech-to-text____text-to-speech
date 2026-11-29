using Vosk;

namespace SpeechApp.Services.Recognition;

/// <summary>Model klasörünü doğrular ve Vosk modelini yükler.</summary>
public sealed class VoskModelLoader : IDisposable
{
    private static readonly string[] RequiredFiles =
        ["final.mdl", "Gr.fst", "HCLr.fst", "mfcc.conf", Path.Combine("ivector", "final.ie")];

    private readonly string _baseDirectory;
    private readonly string _relativePath;
    private Model? _model;

    public VoskModelLoader(string baseDirectory, string relativePath)
    {
        _baseDirectory = baseDirectory;
        _relativePath = relativePath;
    }

    public Model Load()
    {
        if (_model is not null)
        {
            return _model;
        }

        string fullPath = Path.Combine(_baseDirectory, _relativePath);
        string? missing = RequiredFiles.FirstOrDefault(f => !File.Exists(Path.Combine(fullPath, f)));
        if (missing is not null)
        {
            throw new SpeechServiceException(
                $"Türkçe konuşma modeli bulunamadı veya eksik ({missing}).\n\nBeklenen klasör:\n{fullPath}");
        }

        string previousDirectory = Environment.CurrentDirectory;
        try
        {
            // Vosk yerel kütüphanesi Türkçe karakterli tam yolları her sistemde açamaz;
            // bu nedenle model yalnızca ASCII karakter içeren göreli yol ile yüklenir.
            Environment.CurrentDirectory = _baseDirectory;
            Vosk.Vosk.SetLogLevel(-1);
            _model = new Model(_relativePath.Replace('\\', '/'));
            return _model;
        }
        catch (Exception ex)
        {
            throw new SpeechServiceException("Konuşma tanıma modeli yüklenemedi.\n\nAyrıntı: " + ex.Message, ex);
        }
        finally
        {
            Environment.CurrentDirectory = previousDirectory;
        }
    }

    public void Dispose()
    {
        _model?.Dispose();
        _model = null;
    }
}