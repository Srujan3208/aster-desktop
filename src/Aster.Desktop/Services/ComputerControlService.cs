using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Keys = System.Windows.Forms.Keys;
using Screen = System.Windows.Forms.Screen;
using Aster.Desktop.Models;

namespace Aster.Desktop.Services;

public sealed class ComputerControlService
{
    private const uint MouseMove = 0x0001;
    private const uint LeftDown = 0x0002;
    private const uint LeftUp = 0x0004;
    private const uint MouseAbsolute = 0x8000;
    private const uint KeyUp = 0x0002;
    private const uint KeyEventUnicode = 0x0004;
    private const uint InputMouse = 0;
    private const uint InputKeyboard = 1;
    private static readonly TimeSpan MaximumTaskDuration = TimeSpan.FromMinutes(5);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetCursorPos(out POINT point);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint inputCount, INPUT[] inputs, int inputSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint Type;
        public InputUnion Data;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT Mouse;
        [FieldOffset(0)] public KEYBDINPUT Keyboard;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int Dx;
        public int Dy;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort VirtualKey;
        public ushort Scan;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    public async Task ExecuteAsync(AutomationPlan plan, Func<bool> stopped,
        Action<string> report, CancellationToken token, DesktopContextService? desktopContext = null,
        ScreenCaptureService? captureService = null)
    {
        if (plan is null) throw new InvalidOperationException("An approved plan is required.");
        var bounds = Screen.PrimaryScreen?.Bounds
            ?? throw new InvalidOperationException("The primary display is unavailable.");
        var displaySize = captureService?.GetPrimaryScreenSize() ?? (bounds.Width, bounds.Height);
        var captureSize = captureService?.GetLastCaptureSize() ?? (bounds.Width, bounds.Height);
        SafetyPolicy.Validate(plan, captureSize.Item1, captureSize.Item2);

        var taskClock = Stopwatch.StartNew();
        GetCursorPos(out var expectedCursor);
        foreach (var action in plan.Actions)
        {
            token.ThrowIfCancellationRequested();
            if (stopped()) throw new OperationCanceledException("Stopped by user.");
            if (taskClock.Elapsed > MaximumTaskDuration)
                throw new TimeoutException("The task exceeded Aster's five-minute execution limit.");

            // Revalidate immediately before dispatch in case the plan or display changed.
            bounds = Screen.PrimaryScreen?.Bounds
                ?? throw new InvalidOperationException("The primary display is unavailable.");
            displaySize = captureService?.GetPrimaryScreenSize() ?? (bounds.Width, bounds.Height);
            captureSize = captureService?.GetLastCaptureSize() ?? (bounds.Width, bounds.Height);
            SafetyPolicy.ValidateAction(action, captureSize.Item1, captureSize.Item2);
            desktopContext?.ActivateObservedWindow();

            switch (action.Type.ToLowerInvariant())
            {
                case "click":
                    var target = captureService != null
                        ? captureService.MapCapturePointToScreen(action.X!.Value, action.Y!.Value, displaySize.Item1, displaySize.Item2)
                        : (X: action.X!.Value, Y: action.Y!.Value);
                    desktopContext?.EnsureClickIsSafe(target.X, target.Y);
                    expectedCursor = new POINT { X = target.X, Y = target.Y };
                    token.ThrowIfCancellationRequested();
                    SendMouseMoveAndButton(target.X, target.Y, displaySize.Item1, displaySize.Item2);
                    try
                    {
                        await Task.Delay(25, token);
                    }
                    finally
                    {
                        // Always release the mouse button, even when cancellation arrives mid-click.
                        SendMouseButton(LeftUp);
                    }
                    report($"Clicked at {target.X}, {target.Y}.");
                    break;

                case "type":
                    desktopContext?.EnsureTypingTargetIsSafe();
                    await SendUnicodeTextAsync(action.Text ?? string.Empty, token);
                    report("Entered approved text without changing the clipboard.");
                    break;

                case "press":
                    token.ThrowIfCancellationRequested();
                    PressShortcut(action.Key ?? string.Empty);
                    report($"Pressed {action.Key}.");
                    break;

                case "invoke":
                    token.ThrowIfCancellationRequested();
                    if (desktopContext is null)
                        throw new InvalidOperationException("Accessible control execution is unavailable.");
                    desktopContext.InvokeElement(action.ElementId);
                    report($"Activated accessible control {action.ElementId}.");
                    break;

                case "wait":
                    await Task.Delay(action.Milliseconds!.Value, token);
                    report($"Waited {action.Milliseconds} ms.");
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported action '{action.Type}'.");
            }

            await Task.Delay(50, token);
            if (taskClock.Elapsed > MaximumTaskDuration)
                throw new TimeoutException("The task exceeded Aster's five-minute execution limit.");
            if (GetCursorPos(out var currentCursor) &&
                (currentCursor.X != expectedCursor.X || currentCursor.Y != expectedCursor.Y))
                throw new OperationCanceledException("Manual cursor movement detected. Automation yielded control to you.");
        }
    }

    private static async Task SendUnicodeTextAsync(string text, CancellationToken token)
    {
        foreach (var character in text)
        {
            token.ThrowIfCancellationRequested();
            var input = new[]
            {
                new INPUT
                {
                    Type = InputKeyboard,
                    Data = new InputUnion
                    {
                        Keyboard = new KEYBDINPUT { Scan = character, Flags = KeyEventUnicode }
                    }
                },
                new INPUT
                {
                    Type = InputKeyboard,
                    Data = new InputUnion
                    {
                        Keyboard = new KEYBDINPUT { Scan = character, Flags = KeyEventUnicode | KeyUp }
                    }
                }
            };

            var sent = SendInput((uint)input.Length, input, Marshal.SizeOf<INPUT>());
            if (sent != input.Length)
            {
                // Best-effort key-up for the current character if Windows accepted only key-down.
                if (sent == 1)
                {
                    var release = input[1];
                    SendInput(1, new[] { release }, Marshal.SizeOf<INPUT>());
                }
                throw new Win32Exception(Marshal.GetLastWin32Error(),
                    "Windows could not enter the complete approved text.");
            }

            // Yield between characters so Stop can be observed promptly.
            await Task.Yield();
        }
    }

    private static void PressShortcut(string value)
    {
        var keys = value.ToUpperInvariant().Split('+').Select(ParseKey).ToArray();
        var pressed = new List<Keys>();
        try
        {
            foreach (var key in keys)
            {
                Press(key);
                pressed.Add(key);
            }
        }
        finally
        {
            foreach (var key in pressed.AsEnumerable().Reverse())
                Release(key);
        }
    }

    private static Keys ParseKey(string value) => value switch
    {
        "CTRL" => Keys.ControlKey, "ALT" => Keys.Menu, "SHIFT" => Keys.ShiftKey,
        "TAB" => Keys.Tab, "ENTER" => Keys.Enter, "ESC" or "ESCAPE" => Keys.Escape,
        "BACKSPACE" => Keys.Back, "DELETE" => Keys.Delete, "SPACE" => Keys.Space,
        "UP" => Keys.Up, "DOWN" => Keys.Down, "LEFT" => Keys.Left, "RIGHT" => Keys.Right,
        "HOME" => Keys.Home, "END" => Keys.End, "PAGEUP" => Keys.PageUp, "PAGEDOWN" => Keys.PageDown,
        "A" => Keys.A, "C" => Keys.C, "V" => Keys.V, "X" => Keys.X, "Z" => Keys.Z,
        "S" => Keys.S, "F" => Keys.F, "L" => Keys.L,
        _ => throw new InvalidOperationException("Unsupported key.")
    };

    private static void SendMouseMoveAndButton(int x, int y, int screenWidth, int screenHeight)
    {
        if (screenWidth <= 1 || screenHeight <= 1)
            throw new InvalidOperationException("The primary display dimensions are invalid.");

        var absoluteX = (int)Math.Round((double)x * 65535 / (screenWidth - 1));
        var absoluteY = (int)Math.Round((double)y * 65535 / (screenHeight - 1));
        var inputs = new[]
        {
            new INPUT
            {
                Type = InputMouse,
                Data = new InputUnion
                {
                    Mouse = new MOUSEINPUT
                    {
                        Dx = absoluteX,
                        Dy = absoluteY,
                        Flags = MouseMove | MouseAbsolute
                    }
                }
            },
            new INPUT
            {
                Type = InputMouse,
                Data = new InputUnion { Mouse = new MOUSEINPUT { Flags = LeftDown } }
            }
        };
        if (SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>()) != (uint)inputs.Length)
        {
            // If Windows accepted the button-down but rejected the rest, release defensively.
            try { SendMouseButton(LeftUp); } catch { }
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows could not complete the mouse click.");
        }
    }

    private static void SendMouseButton(uint flags)
    {
        var input = new INPUT
        {
            Type = InputMouse,
            Data = new InputUnion { Mouse = new MOUSEINPUT { Flags = flags } }
        };
        if (SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>()) != 1)
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows could not complete the mouse action.");
    }

    private static void SendKeyboardButton(Keys key, bool keyUp)
    {
        var input = new INPUT
        {
            Type = InputKeyboard,
            Data = new InputUnion
            {
                Keyboard = new KEYBDINPUT
                {
                    VirtualKey = (ushort)key,
                    Flags = keyUp ? KeyUp : 0
                }
            }
        };
        if (SendInput(1, new[] { input }, Marshal.SizeOf<INPUT>()) != 1)
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows could not complete the keyboard action.");
    }

    private static void Press(Keys key) => SendKeyboardButton(key, false);
    private static void Release(Keys key) => SendKeyboardButton(key, true);
}
