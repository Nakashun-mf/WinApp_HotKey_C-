using System.Runtime.InteropServices;
using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

public class HotkeyManager : IDisposable
{
    private const int WM_HOTKEY = 0x0312;

    private readonly Form _window;
    private readonly Dictionary<int, HotkeySetting> _registrations = new();
    private int _idSeed = 0;
    private bool _disposed;

    public event EventHandler<HotkeySetting>? HotkeyTriggered;

    public HotkeyManager(Form window)
    {
        _window = window;
    }

    public void Apply(IEnumerable<HotkeySetting> hotkeys, bool enabled)
    {
        UnregisterAll();
        _idSeed = 0;
        if (!enabled)
        {
            return;
        }

        foreach (var setting in hotkeys.Where(h => h.Enabled))
        {
            TryRegister(setting);
        }
    }

    public bool HandleWndProc(ref Message m)
    {
        if (m.Msg != WM_HOTKEY)
        {
            return false;
        }

        var id = m.WParam.ToInt32();
        if (_registrations.TryGetValue(id, out var setting))
        {
            HotkeyTriggered?.Invoke(this, setting);
            return true;
        }

        return false;
    }

    public void UnregisterAll()
    {
        foreach (var kv in _registrations.Keys.ToList())
        {
            UnregisterHotKey(_window.Handle, kv);
        }
        _registrations.Clear();
    }

    private void TryRegister(HotkeySetting setting)
    {
        if (setting.Key == Keys.None)
        {
            return;
        }

        var modifiers = BuildModifiers(setting);
        var id = ++_idSeed;
        if (RegisterHotKey(_window.Handle, id, modifiers, (uint)setting.Key))
        {
            _registrations[id] = setting;
        }
    }

    private static uint BuildModifiers(HotkeySetting setting)
    {
        uint mod = 0;
        if (setting.ModAlt) mod |= 0x1;
        if (setting.ModCtrl) mod |= 0x2;
        if (setting.ModShift) mod |= 0x4;
        if (setting.ModWin) mod |= 0x8;
        return mod;
    }

    public void Dispose()
    {
        if (_disposed) return;
        UnregisterAll();
        _disposed = true;
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}

