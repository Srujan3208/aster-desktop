using System.Speech.Synthesis;

namespace Aster.Desktop.Services;

/// <summary>
/// Local Windows text-to-speech output. Speech stays on the device and is never sent to the model provider.
/// </summary>
public sealed class VoiceOutputService : IDisposable
{
    private SpeechSynthesizer? _synthesizer;

    public event EventHandler<string>? StatusChanged;

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("There is no response to speak.", nameof(text));

        try
        {
            _synthesizer ??= new SpeechSynthesizer();
            _synthesizer.SpeakAsyncCancelAll();
            _synthesizer.SpeakAsync(text);
            StatusChanged?.Invoke(this, "Speaking response…");
        }
        catch (Exception ex)
        {
            StatusChanged?.Invoke(this, "Speech output unavailable: " + ex.Message);
            throw;
        }
    }

    public void Stop()
    {
        try
        {
            _synthesizer?.SpeakAsyncCancelAll();
            StatusChanged?.Invoke(this, "Speech stopped");
        }
        catch (ObjectDisposedException) { }
    }

    public void Dispose()
    {
        Stop();
        _synthesizer?.Dispose();
        _synthesizer = null;
    }
}
