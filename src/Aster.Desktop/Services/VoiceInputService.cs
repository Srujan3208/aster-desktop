using System.Speech.Recognition;

namespace Aster.Desktop.Services;

public sealed class VoiceInputService : IDisposable
{
    private SpeechRecognitionEngine? _engine;
    private bool _grammarLoaded;
    private bool _handlerAttached;
    public event EventHandler<string>? TranscriptReady;
    public event EventHandler<string>? StatusChanged;

    public bool Start()
    {
        try
        {
            _engine ??= new SpeechRecognitionEngine();
            if (!_grammarLoaded)
            {
                _engine.LoadGrammar(new DictationGrammar());
                _grammarLoaded = true;
            }
            _engine.SetInputToDefaultAudioDevice();
            if (!_handlerAttached)
            {
                _engine.SpeechRecognized += OnSpeechRecognized;
                _handlerAttached = true;
            }
            _engine.RecognizeAsync(RecognizeMode.Multiple);
            StatusChanged?.Invoke(this, "Listening…");
            return true;
        }
        catch (Exception ex)
        {
            StatusChanged?.Invoke(this, "Voice unavailable: " + ex.Message);
            return false;
        }
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (e.Result.Confidence >= 0.60 && !string.IsNullOrWhiteSpace(e.Result.Text))
            TranscriptReady?.Invoke(this, e.Result.Text);
    }

    public void Stop()
    {
        try { _engine?.RecognizeAsyncCancel(); } catch { }
    }

    public void Dispose()
    {
        Stop();
        _engine?.Dispose();
        _engine = null;
    }
}
