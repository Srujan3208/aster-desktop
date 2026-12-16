using System.Runtime.InteropServices;
using System.ComponentModel;
using Keys = System.Windows.Forms.Keys;
using Aster.Desktop.Models;

namespace Aster.Desktop.Services;

public sealed class ComputerControlService
{
    private const uint LeftDown = 0x0002, LeftUp = 0x0004, KeyUp = 0x0002;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")]
    private static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extraInfo);
    [DllImport("user32.dll")]
    private static extern void keybd_event(byte virtualKey, byte scanCode, uint flags, UIntPtr extraInfo);
    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT point);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    public async Task ExecuteAsync(AutomationPlan plan, Func<bool> stopped,
        Action<string> report, CancellationToken token)
    {
        GetCursorPos(out var expectedCursor);
        foreach (var action in plan.Actions)
        {
            token.ThrowIfCancellationRequested();
            if (stopped()) throw new OperationCanceledException("Stopped by user.");
            switch (action.Type.ToLowerInvariant())
            {
                case "click":
                    if (!SetCursorPos(action.X!.Value, action.Y!.Value))
                        throw new Win32Exception(Marshal.GetLastWin32Error(), "Windows could not position the pointer.");
                    expectedCursor = new POINT { X = action.X.Value, Y = action.Y.Value };
                    await Task.Delay(100, token);
                    mouse_event(LeftDown, 0, 0, 0, UIntPtr.Zero);
                    mouse_event(LeftUp, 0, 0, 0, UIntPtr.Zero);
                    report($"Clicked at {action.X}, {action.Y}.");
                    break;
                case "type":
                    System.Windows.Clipboard.SetText(action.Text ?? "");
                    Press(Keys.ControlKey);
                    try
                    {
                        Press(Keys.V);
                    }
                    finally
                    {
                        Release(Keys.V);
                        Release(Keys.ControlKey);
                    }
                    report("Pasted approved text.");
                    break;
                case "press":
                    PressShortcut(action.Key ?? "");
                    report($"Pressed {action.Key}.");
                    break;
                case "wait":
                    await Task.Delay(action.Milliseconds!.Value, token);
                    report($"Waited {action.Milliseconds} ms.");
                    break;
            }
            await Task.Delay(160, token);
            if (GetCursorPos(out var currentCursor) &&
                (currentCursor.X != expectedCursor.X || currentCursor.Y != expectedCursor.Y))
                throw new OperationCanceledException("Manual cursor movement detected. Automation yielded control to you.");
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

    private static void Press(Keys key) => keybd_event((byte)key, 0, 0, UIntPtr.Zero);
    private static void Release(Keys key) => keybd_event((byte)key, 0, KeyUp, UIntPtr.Zero);
}
