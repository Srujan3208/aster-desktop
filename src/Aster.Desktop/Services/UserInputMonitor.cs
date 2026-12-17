using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Aster.Desktop.Services;

/// <summary>
/// Observes physical keyboard and mouse input while automation is active.
/// Events injected by Aster through SendInput are ignored. Hooks are installed
/// on the WPF dispatcher thread, which already owns a Windows message pump.
/// </summary>
public sealed class UserInputMonitor : IDisposable
{
    private const int WhKeyboardLl = 13;
    private const int WhMouseLl = 14;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int WmMouseMove = 0x0200;
    private const int WmLeftButtonDown = 0x0201;
    private const int WmRightButtonDown = 0x0204;
    private const int WmMiddleButtonDown = 0x0207;
    private const int WmMouseWheel = 0x020A;
    private const int WmXButtonDown = 0x020B;
    private const uint LlkhfInjected = 0x10;
    private const uint LlmhfInjected = 0x01;

    private delegate IntPtr HookProc(int code, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardHookData
    {
        public uint VirtualKey;
        public uint ScanCode;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseHookData
    {
        public int X;
        public int Y;
        public uint MouseData;
        public uint Flags;
        public uint Time;
        public UIntPtr ExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, HookProc callback, IntPtr module, uint threadId);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? moduleName);

    private readonly HookProc _keyboardCallback;
    private readonly HookProc _mouseCallback;
    private IntPtr _keyboardHook;
    private IntPtr _mouseHook;
    private bool _disposed;

    public event EventHandler<string>? UserInputDetected;

    public UserInputMonitor()
    {
        _keyboardCallback = KeyboardCallback;
        _mouseCallback = MouseCallback;
    }

    public void Start()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UserInputMonitor));
        if (_keyboardHook != IntPtr.Zero || _mouseHook != IntPtr.Zero)
            throw new InvalidOperationException("Input monitoring is already active.");

        var module = GetModuleHandle(null);
        _keyboardHook = SetWindowsHookEx(WhKeyboardLl, _keyboardCallback, module, 0);
        if (_keyboardHook == IntPtr.Zero)
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not monitor physical keyboard input.");

        _mouseHook = SetWindowsHookEx(WhMouseLl, _mouseCallback, module, 0);
        if (_mouseHook == IntPtr.Zero)
        {
            var error = Marshal.GetLastWin32Error();
            UnhookWindowsHookEx(_keyboardHook);
            _keyboardHook = IntPtr.Zero;
            throw new Win32Exception(error, "Could not monitor physical mouse input.");
        }
    }

    private IntPtr KeyboardCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0 && (wParam.ToInt32() == WmKeyDown || wParam.ToInt32() == WmSysKeyDown))
        {
            var data = Marshal.PtrToStructure<KeyboardHookData>(lParam);
            if ((data.Flags & LlkhfInjected) == 0)
                UserInputDetected?.Invoke(this, "Physical keyboard input detected. Automation yielded control.");
        }
        return CallNextHookEx(_keyboardHook, code, wParam, lParam);
    }

    private IntPtr MouseCallback(int code, IntPtr wParam, IntPtr lParam)
    {
        var message = wParam.ToInt32();
        if (code >= 0 && (message == WmMouseMove || message == WmLeftButtonDown ||
            message == WmRightButtonDown || message == WmMiddleButtonDown ||
            message == WmMouseWheel || message == WmXButtonDown))
        {
            var data = Marshal.PtrToStructure<MouseHookData>(lParam);
            if ((data.Flags & LlmhfInjected) == 0)
                UserInputDetected?.Invoke(this, "Physical mouse input detected. Automation yielded control.");
        }
        return CallNextHookEx(_mouseHook, code, wParam, lParam);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_mouseHook != IntPtr.Zero) { UnhookWindowsHookEx(_mouseHook); _mouseHook = IntPtr.Zero; }
        if (_keyboardHook != IntPtr.Zero) { UnhookWindowsHookEx(_keyboardHook); _keyboardHook = IntPtr.Zero; }
    }
}
