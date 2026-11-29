using NAudio;
using NAudio.Wave;
using SpeechApp.Models;

namespace SpeechApp.Services.Recognition;

/// <summary>
/// Mikrofondan gelen sesi çözücüye aktarır, sonuçları olaylarla bildirir.
/// Tüm olaylar arayüz iş parçacığında tetiklenir.
/// </summary>
public sealed class SpeechRecognitionService : IDisposable
{
    private const int SampleRate = 16000;
    private const int BufferMilliseconds = 100;
    private const int SilentBufferLimit = 60; // 60 x 100 ms = 6 saniye
    private const int SilenceThreshold = 330; // Tam ölçeğin yaklaşık %1'i; hat gürültüsünü sessizlik sayar.

    private readonly Func<ISpeechDecoder> _decoderFactory;
    private readonly SynchronizationContext _uiContext;
    private readonly object _sync = new();

    private ISpeechDecoder? _decoder;
    private WaveIn? _microphone;
    private TaskCompletionSource? _stopCompletion;
    private volatile bool _paused;
    private int _silentBuffers;

    public SpeechRecognitionService(Func<ISpeechDecoder> decoderFactory)
    {
        _decoderFactory = decoderFactory;
        _uiContext = SynchronizationContext.Current ?? new SynchronizationContext();
    }

    public event EventHandler? StateChanged;
    public event EventHandler<string>? PartialTextChanged;
    public event EventHandler<TranscriptEntry>? TextRecognized;
    public event EventHandler<int>? LevelChanged;
    public event EventHandler<string>? ErrorOccurred;
    public event EventHandler? SilenceDetected;

    public RecognitionState State { get; private set; } = RecognitionState.Idle;

    public static IReadOnlyList<MicrophoneDevice> GetMicrophones() =>
        Enumerable.Range(0, WaveIn.DeviceCount)
            .Select(i => new MicrophoneDevice(i, WaveIn.GetCapabilities(i).ProductName))
            .ToList();

    public async Task StartAsync(MicrophoneDevice microphone)
    {
        if (State != RecognitionState.Idle)
        {
            return;
        }

        SetState(RecognitionState.Loading);
        try
        {
            // Model yükleme birkaç saniye sürebilir; arayüz donmasın diye arka planda yapılır.
            _decoder = await Task.Run(_decoderFactory);
            OpenMicrophone(microphone);
            SetState(RecognitionState.Listening);
        }
        catch (Exception ex)
        {
            Release();
            SetState(RecognitionState.Idle);
            throw ToUserError(ex);
        }
    }

    public void Pause()
    {
        if (State != RecognitionState.Listening)
        {
            return;
        }

        _paused = true;
        FlushDecoder();
        RaiseOnUi(() => LevelChanged?.Invoke(this, 0));
        SetState(RecognitionState.Paused);
    }

    public void Resume()
    {
        if (State != RecognitionState.Paused)
        {
            return;
        }

        _silentBuffers = 0;
        _paused = false;
        SetState(RecognitionState.Listening);
    }

    public async Task StopAsync()
    {
        if (State is not (RecognitionState.Listening or RecognitionState.Paused))
        {
            return;
        }

        SetState(RecognitionState.Stopping);
        _stopCompletion = new TaskCompletionSource();
        _microphone!.StopRecording();

        // Aygıt yanıt vermezse sonsuza kadar beklenmez.
        await Task.WhenAny(_stopCompletion.Task, Task.Delay(2000));
        Finish();
    }

    public void Dispose() => Release();

    private void OpenMicrophone(MicrophoneDevice device)
    {
        _paused = false;
        _silentBuffers = 0;
        _microphone = new WaveIn
        {
            DeviceNumber = device.Number,
            WaveFormat = new WaveFormat(SampleRate, 16, 1),
            BufferMilliseconds = BufferMilliseconds
        };
        _microphone.DataAvailable += Microphone_DataAvailable;
        _microphone.RecordingStopped += Microphone_RecordingStopped;
        _microphone.StartRecording();
    }

    // Arka plan iş parçacığında çalışır.
    private void Microphone_DataAvailable(object? sender, WaveInEventArgs e)
    {
        if (_paused)
        {
            return;
        }

        try
        {
            byte[] buffer = e.Buffer;
            int count = e.BytesRecorded;
            int level = CalculateLevel(buffer, count, out bool isSilent);
            CheckSilence(isSilent);

            string text;
            bool completed;
            lock (_sync)
            {
                if (_decoder is null || _paused)
                {
                    return;
                }

                completed = _decoder.Process(buffer, count, out text);
            }

            RaiseOnUi(() =>
            {
                if (State != RecognitionState.Listening)
                {
                    level = 0;
                }

                LevelChanged?.Invoke(this, level);
                if (completed)
                {
                    PublishResult(text);
                }
                else if (State == RecognitionState.Listening)
                {
                    PartialTextChanged?.Invoke(this, text);
                }
            });
        }
        catch (Exception ex)
        {
            RaiseOnUi(async () =>
            {
                await StopAsync();
                ErrorOccurred?.Invoke(this, "Konuşma çözümlenirken bir sorun oluştu: " + ex.Message);
            });
        }
    }

    private void Microphone_RecordingStopped(object? sender, StoppedEventArgs e) =>
        _uiContext.Post(_ =>
        {
            if (!ReferenceEquals(sender, _microphone))
            {
                return;
            }

            if (State == RecognitionState.Stopping)
            {
                _stopCompletion?.TrySetResult();
                return;
            }

            // Kullanıcı durdurmadan kayıt bittiyse (ör. mikrofon çıkarıldı) bildirilir.
            Finish();
            ErrorOccurred?.Invoke(this,
                "Mikrofon bağlantısı kesildi. Aygıtı kontrol edip yeniden başlatın."
                + (e.Exception is null ? "" : "\n\nAyrıntı: " + e.Exception.Message));
        }, null);

    private void Finish()
    {
        FlushDecoder();
        Release();
        PartialTextChanged?.Invoke(this, string.Empty);
        LevelChanged?.Invoke(this, 0);
        SetState(RecognitionState.Idle);
    }

    private void FlushDecoder()
    {
        string text;
        lock (_sync)
        {
            text = _decoder?.Flush() ?? string.Empty;
        }

        PublishResult(text);
    }

    private void PublishResult(string text)
    {
        PartialTextChanged?.Invoke(this, string.Empty);
        if (!string.IsNullOrWhiteSpace(text))
        {
            TextRecognized?.Invoke(this, new TranscriptEntry(DateTime.Now, text));
        }
    }

    private void Release()
    {
        WaveIn? microphone = _microphone;
        _microphone = null;
        if (microphone is not null)
        {
            microphone.DataAvailable -= Microphone_DataAvailable;
            microphone.RecordingStopped -= Microphone_RecordingStopped;
            microphone.Dispose();
        }

        lock (_sync)
        {
            _decoder?.Dispose();
            _decoder = null;
        }
    }

    private void CheckSilence(bool isSilent)
    {
        _silentBuffers = isSilent ? _silentBuffers + 1 : 0;
        if (_silentBuffers == SilentBufferLimit)
        {
            RaiseOnUi(() => SilenceDetected?.Invoke(this, EventArgs.Empty));
        }
    }

    /// <summary>Ses düzeyini 0-100 arasında hesaplar.</summary>
    private static int CalculateLevel(byte[] buffer, int count, out bool isSilent)
    {
        int peak = 0;
        for (int i = 0; i + 1 < count; i += 2)
        {
            peak = Math.Max(peak, Math.Abs((int)BitConverter.ToInt16(buffer, i)));
        }

        isSilent = peak < SilenceThreshold;
        return Math.Min(100, peak * 100 / short.MaxValue);
    }

    private static SpeechServiceException ToUserError(Exception ex) => ex switch
    {
        SpeechServiceException known => known,
        MmException => new SpeechServiceException(
            "Mikrofona erişilemedi.\n\n"
            + "• Mikrofonun bağlı olduğunu kontrol edin.\n"
            + "• Ayarlar > Gizlilik ve güvenlik > Mikrofon bölümünden masaüstü uygulamalarına izin verin.\n"
            + "• Mikrofonu başka bir uygulamanın kullanmadığından emin olun.\n\nAyrıntı: " + ex.Message, ex),
        DllNotFoundException or BadImageFormatException => new SpeechServiceException(
            "Konuşma tanıma kütüphanesi (libvosk) yüklenemedi. Uygulama 64 bit Windows üzerinde çalıştırılmalıdır.", ex),
        _ => new SpeechServiceException("Konuşma tanıma başlatılamadı.\n\nAyrıntı: " + ex.Message, ex)
    };

    private void RaiseOnUi(Action action) => _uiContext.Post(_ => action(), null);

    private void SetState(RecognitionState state)
    {
        if (State == state)
        {
            return;
        }

        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}