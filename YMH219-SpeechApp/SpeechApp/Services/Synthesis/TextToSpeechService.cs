using NAudio.Wave;
using SpeechApp.Models;

namespace SpeechApp.Services.Synthesis;

/// <summary>
/// Metni seçilen sağlayıcı ile sese çevirir ve çalar.
/// Arayüz iş parçacığında oluşturulmalı ve oradan kullanılmalıdır.
/// </summary>
public sealed class TextToSpeechService : IDisposable
{
    private readonly IReadOnlyList<ISpeechSynthesisProvider> _providers;
    private readonly SynchronizationContext _uiContext;

    private CancellationTokenSource? _cancellation;
    private WaveOut? _player;
    private WaveFileReader? _reader;
    private float _volume = 1f;

    public TextToSpeechService(params ISpeechSynthesisProvider[] providers)
    {
        _providers = providers;
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
    }

    public event EventHandler? StateChanged;
    public event EventHandler<string>? ErrorOccurred;

    public SpeechState State { get; private set; } = SpeechState.Idle;

    /// <summary>0 ile 1 arası ses düzeyi.</summary>
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0f, 1f);
            if (_player is not null)
            {
                _player.Volume = _volume;
            }
        }
    }

    /// <summary>Tüm sağlayıcıların seslerini, Türkçe olanlar başta olacak şekilde döndürür.</summary>
    public IReadOnlyList<VoiceOption> GetVoices()
    {
        var voices = new List<VoiceOption>();
        foreach (ISpeechSynthesisProvider provider in _providers)
        {
            try
            {
                voices.AddRange(provider.GetVoices());
            }
            catch (Exception)
            {
                // Bir altyapı kullanılamıyorsa diğerinin sesleriyle devam edilir.
                // Hiç ses bulunamazsa arayüz kullanıcıyı uyarır.
            }
        }

        // Aynı ses iki altyapıda da bulunabilir; listede bir kez gösterilir.
        return voices
            .DistinctBy(v => v.Name)
            .OrderByDescending(v => v.Language.StartsWith("tr", StringComparison.OrdinalIgnoreCase))
            .ThenBy(v => v.Name)
            .ToList();
    }

    public async Task SpeakAsync(string text, VoiceOption voice, int rate)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new SpeechServiceException("Lütfen önce okunacak bir metin yazın.");
        }

        Stop();

        var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        SetState(SpeechState.Preparing);

        try
        {
            Stream audio = await voice.Provider.SynthesizeAsync(text, voice, rate, cancellation.Token);
            if (cancellation.IsCancellationRequested)
            {
                audio.Dispose();
                return;
            }

            StartPlayback(audio);
            SetState(SpeechState.Speaking);
        }
        catch (Exception) when (cancellation.IsCancellationRequested)
        {
            // Kullanıcı hazırlık sırasında durdurdu; hata değildir.
        }
        catch (Exception ex)
        {
            Stop();
            throw new SpeechServiceException(
                "Metin seslendirilemedi. Hoparlör/kulaklık bağlantısını ve seçilen sesi kontrol edin.\n\nAyrıntı: " + ex.Message, ex);
        }
    }

    public void Pause()
    {
        if (State == SpeechState.Speaking)
        {
            _player?.Pause();
            SetState(SpeechState.Paused);
        }
    }

    public void Resume()
    {
        if (State == SpeechState.Paused)
        {
            _player?.Play();
            SetState(SpeechState.Speaking);
        }
    }

    public void Stop()
    {
        _cancellation?.Cancel();
        _cancellation = null;
        ReleasePlayer();
        SetState(SpeechState.Idle);
    }

    public void Dispose()
    {
        _cancellation?.Cancel();
        ReleasePlayer();
    }

    private void StartPlayback(Stream audio)
    {
        // Alanlara hemen atanır; Init hata verirse Stop() kaynakları serbest bırakır.
        _reader = new WaveFileReader(audio);
        _player = new WaveOut();
        _player.PlaybackStopped += Player_PlaybackStopped;
        _player.Init(_reader);
        _player.Volume = _volume;
        _player.Play();
    }

    private void Player_PlaybackStopped(object? sender, StoppedEventArgs e) =>
        _uiContext.Post(_ =>
        {
            // Eski bir çalıcıdan gecikmeli gelen olay yok sayılır.
            if (!ReferenceEquals(sender, _player))
            {
                return;
            }

            Stop();
            if (e.Exception is not null)
            {
                ErrorOccurred?.Invoke(this, "Ses çalınırken bir sorun oluştu: " + e.Exception.Message);
            }
        }, null);

    private void ReleasePlayer()
    {
        WaveOut? player = _player;
        _player = null;

        if (player is not null)
        {
            player.PlaybackStopped -= Player_PlaybackStopped;
            player.Dispose();
        }

        _reader?.Dispose();
        _reader = null;
    }

    private void SetState(SpeechState state)
    {
        if (State == state)
        {
            return;
        }

        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}