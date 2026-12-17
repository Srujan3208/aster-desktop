using System.Runtime.InteropServices;
using System.IO;
using MessageBox = System.Windows.MessageBox;
using Color = System.Windows.Media.Color;
using Brushes = System.Windows.Media.Brushes;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Aster.Desktop.Models;
using Aster.Desktop.Services;

namespace Aster.Desktop;

public partial class MainWindow : Window
{
    private const int HotKeyId = 0xA57;
    private const uint ModAlt = 0x0001, ModControl = 0x0002, VkPause = 0x13;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hwnd, int id, uint modifiers, uint key);
    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hwnd, int id);

    private readonly SettingsService _settings = new();
    private readonly ScreenCaptureService _capture = new();
    private readonly DesktopContextService _desktopContext = new();
    private readonly ModelPlannerService _planner = new();
    private readonly ComputerControlService _computer = new();
    private readonly VoiceInputService _voice = new();
    private readonly VoiceOutputService _voiceOutput = new();
    private readonly SessionHistoryService _history = new();
    private string _lastResponse = string.Empty;
    private AutomationPlan? _plan;
    private CancellationTokenSource? _cts;
    private bool _stopped;

    public MainWindow()
    {
        InitializeComponent();
        _history.Record("Application", "Aster Desktop started");
        _voice.TranscriptReady += (_, text) => Dispatcher.Invoke(() =>
            PromptBox.Text = string.IsNullOrWhiteSpace(PromptBox.Text) ? text : PromptBox.Text + " " + text);
        _voice.StatusChanged += (_, status) => Dispatcher.Invoke(() => SetStatus(status));
        _voiceOutput.StatusChanged += (_, status) => Dispatcher.Invoke(() =>
        {
            SetStatus(status);
            StopSpeechButton.IsEnabled = status.StartsWith("Speaking", StringComparison.OrdinalIgnoreCase);
        });
        Loaded += (_, _) => RegisterStopHotKey();
        Closed += (_, _) =>
        {
            _history.Record("Application", "Aster Desktop closed");
            _voice.Dispose();
            _planner.Dispose();
            _voiceOutput.Dispose();
            _cts?.Cancel();
            UnregisterHotKey(new WindowInteropHelper(this).Handle, HotKeyId);
        };
    }

    private void RegisterStopHotKey()
    {
        var handle = new WindowInteropHelper(this).Handle;
        RegisterHotKey(handle, HotKeyId, ModControl | ModAlt, VkPause);
        HwndSource.FromHwnd(handle)?.AddHook(WindowMessageHook);
    }

    private IntPtr WindowMessageHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == 0x0312 && wParam.ToInt32() == HotKeyId)
        {
            StopRun();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private async void Plan_Click(object sender, RoutedEventArgs e)
    {
        var instruction = PromptBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(instruction))
        {
            MessageBox.Show(this, "Describe the task first.", "Aster", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var config = _settings.Load();
        if (string.IsNullOrWhiteSpace(config.Model) || string.IsNullOrWhiteSpace(_settings.GetApiKey()))
        {
            Settings_Click(sender, e);
            return;
        }

        var consent = MessageBox.Show(this,
            "Aster will capture one still image of your primary display and read a limited accessibility outline of the foreground window (control labels only; it does not read text-field contents or password fields). The image, your instruction and that outline will be sent to the model provider configured in Settings. The provider's own data-retention policy applies. No continuous screen recording is used. Continue?",
            "Screen sharing consent", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (consent != MessageBoxResult.Yes)
        {
            _history.Record("Capture declined", "The user did not consent to send a screen image to the configured provider");
            SetStatus("Screen capture cancelled");
            return;
        }

        try
        {
            SetBusy(true, "Capturing screen…");
            AddMessage("You", instruction);
            _history.Record("Request", "A desktop task was submitted after screen and accessibility-context consent");
            var accessibilityOutline = _desktopContext.ReadForegroundOutline();
            var screenshot = await _capture.CapturePrimaryScreenAsync();
            ShowPreview(screenshot);
            CaptureMeta.Text = DateTime.Now.ToString("t") + " • one-time capture";
            SetStatus("Planning…");
            _cts = new CancellationTokenSource();
            _plan = await _planner.CreatePlanAsync(config.BaseUrl, config.Model, _settings.GetApiKey(),
                instruction, screenshot, _cts.Token, accessibilityOutline);

            var screen = _capture.GetPrimaryScreenSize();
            SafetyPolicy.Validate(_plan, screen.Width, screen.Height);
            PlanList.Items.Clear();
            foreach (var action in _plan.Actions) PlanList.Items.Add(action.ToString());
            PlanCount.Text = _plan.Actions.Count + " actions";
            RunPlanButton.IsEnabled = _plan.Actions.Count > 0;
            _lastResponse = _plan.Message;
            SpeakResponseButton.IsEnabled = !string.IsNullOrWhiteSpace(_lastResponse);
            AddMessage("Aster", _plan.Message);
            _history.Record("Plan", $"A plan with {_plan.Actions.Count} validated actions was prepared");
            SetStatus("Plan ready for review");
        }
        catch (Exception ex)
        {
            AddMessage("Aster", "I couldn't create a safe plan: " + ex.Message);
            _history.Record("Planning failed", ex.GetType().Name);
            SetStatus("Needs attention");
            _plan = null;
            RunPlanButton.IsEnabled = false;
        }
        finally { SetBusy(false, StatusText.Text); }
    }

    private async void RunPlan_Click(object sender, RoutedEventArgs e)
    {
        if (_plan is null || _plan.Actions.Count == 0) return;
        var preview = string.Join(Environment.NewLine, _plan.Actions.Select((a, i) => $"{i + 1}. {a}"));
        var answer = MessageBox.Show(this,
            "Review these actions. They will control your active desktop.\n\n" + preview + "\n\nProceed?",
            "Approve desktop actions", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (answer != MessageBoxResult.Yes)
        {
            _history.Record("Plan declined", "The proposed action plan was not executed");
            return;
        }

        try
        {
            _stopped = false;
            _cts = new CancellationTokenSource();
            using var inputMonitor = new UserInputMonitor();
            inputMonitor.UserInputDetected += reason =>
            {
                _history.Record("Manual takeover", "Physical user input interrupted desktop automation");
                StopRun();
            };
            inputMonitor.Start();
            SetBusy(true, "Executing approved plan…");
            StopButton.IsEnabled = true;
            _history.Record("Execution", "User approved desktop automation; physical input monitoring enabled");
            await _computer.ExecuteAsync(_plan, () => _stopped,
                text => Dispatcher.Invoke(() => SetStatus(text)), _cts.Token);
            AddMessage("Aster", "The approved action plan finished.");
            _history.Record("Completed", "Approved desktop automation finished");
            SetStatus("Completed");
        }
        catch (OperationCanceledException)
        {
            AddMessage("Aster", "Execution stopped. You are back in control.");
            _history.Record("Stopped", "Desktop automation yielded control");
            SetStatus("Stopped");
        }
        catch (Exception ex)
        {
            AddMessage("Aster", "Execution halted: " + ex.Message);
            _history.Record("Execution halted", ex.GetType().Name);
            SetStatus("Halted");
        }
        finally
        {
            SetBusy(false, StatusText.Text);
            StopButton.IsEnabled = false;
            RunPlanButton.IsEnabled = false;
            _plan = null;
        }
    }

    private void Stop_Click(object sender, RoutedEventArgs e) => StopRun();

    private void StopRun()
    {
        _stopped = true;
        _cts?.Cancel();
        _history.Record("Stop requested", "User requested immediate cancellation");
        Dispatcher.Invoke(() =>
        {
            StopButton.IsEnabled = false;
            RunPlanButton.IsEnabled = false;
            SetStatus("Stop requested");
        });
    }

    private void Voice_Click(object sender, RoutedEventArgs e)
    {
        if (VoiceButton.Content?.ToString()?.Contains("Stop") == true)
        {
            _voice.Stop();
            VoiceButton.Content = "Voice";
            _history.Record("Voice", "Speech recognition stopped");
        }
        else if (_voice.Start())
        {
            VoiceButton.Content = "Stop voice";
            _history.Record("Voice", "Speech recognition started");
        }
    }

    private void SpeakResponse_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_lastResponse)) return;
        try
        {
            _voiceOutput.Speak(_lastResponse);
            StopSpeechButton.IsEnabled = true;
        }
        catch (Exception ex)
        {
            AddMessage("Aster", "Speech output could not start: " + ex.Message);
            StopSpeechButton.IsEnabled = false;
        }
    }

    private void StopSpeech_Click(object sender, RoutedEventArgs e)
    {
        _voiceOutput.Stop();
        StopSpeechButton.IsEnabled = false;
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        new SettingsWindow(_settings) { Owner = this }.ShowDialog();
        _history.Record("Settings", "Settings dialog opened");
        SetStatus("Settings checked");
    }

    private void NewSession_Click(object sender, RoutedEventArgs e)
    {
        PromptBox.Clear();
        ConversationPanel.Children.Clear();
        _lastResponse = string.Empty;
        SpeakResponseButton.IsEnabled = false;
        _voiceOutput.Stop();
        StopSpeechButton.IsEnabled = false;
        PlanList.Items.Clear();
        PlanCount.Text = "0 actions";
        RunPlanButton.IsEnabled = false;
        _plan = null;
        PreviewImage.Source = null;
        PreviewImage.Visibility = Visibility.Collapsed;
        PreviewPlaceholder.Visibility = Visibility.Visible;
        CaptureMeta.Text = "Not captured";
        _history.Record("Session", "New in-memory session started");
        SetStatus("Ready");
    }

    private void History_Click(object sender, RoutedEventArgs e)
    {
        var entries = _history.ReadRecent();
        var text = entries.Count == 0
            ? "No activity has been recorded yet."
            : string.Join(Environment.NewLine, entries.Select(item =>
                $"{item.Timestamp.LocalDateTime:g}  {item.Event} — {item.Detail}"));
        MessageBox.Show(this, text, "Recent activity (stored locally)", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ShowPreview(byte[] bytes)
    {
        var bitmap = new BitmapImage();
        using var stream = new MemoryStream(bytes);
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        PreviewImage.Source = bitmap;
        PreviewImage.Visibility = Visibility.Visible;
        PreviewPlaceholder.Visibility = Visibility.Collapsed;
    }

    private void AddMessage(string speaker, string message)
    {
        var card = new System.Windows.Controls.Border
        {
            Background = new SolidColorBrush(Color.FromRgb(32, 38, 49)),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(13),
            Margin = new Thickness(0, 0, 0, 10)
        };
        var stack = new System.Windows.Controls.StackPanel();
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = speaker.ToUpperInvariant(),
            Foreground = new SolidColorBrush(Color.FromRgb(183, 243, 107)),
            FontSize = 10, FontWeight = FontWeights.Bold
        });
        stack.Children.Add(new System.Windows.Controls.TextBlock
        {
            Text = message, Foreground = Brushes.WhiteSmoke, FontSize = 12,
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0)
        });
        card.Child = stack;
        ConversationPanel.Children.Add(card);
    }

    private void SetStatus(string text)
    {
        StatusText.Text = text;
        StatusDot.Fill = text.IndexOf("stop", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         text.IndexOf("halt", StringComparison.OrdinalIgnoreCase) >= 0
            ? new SolidColorBrush(Color.FromRgb(255, 110, 110))
            : new SolidColorBrush(Color.FromRgb(183, 243, 107));
    }

    private void SetBusy(bool busy, string status)
    {
        foreach (var button in FindButtons(this))
            if (button.Content?.ToString()?.Contains("Capture") == true) button.IsEnabled = !busy;
        if (!busy) SetStatus(status);
        if (!busy) StopButton.IsEnabled = false;
    }

    private static IEnumerable<System.Windows.Controls.Button> FindButtons(DependencyObject parent)
    {
        for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, i);
            if (child is System.Windows.Controls.Button button) yield return button;
            foreach (var nested in FindButtons(child)) yield return nested;
        }
    }
}
