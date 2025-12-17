using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinApp_HotKey.Core;

/// <summary>
/// 低レベルキーボードフックを使ってキー入力を記録するサービス。
/// ActionEditorForm などから一時的に利用する前提のため、
/// StartRecording/StopRecording のペアでの使用を想定する。
/// </summary>
public sealed class KeyRecordingService : IDisposable
{
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

    private readonly List<RecordedKeyEvent> _events = new();
    private readonly object _sync = new();

    private LowLevelKeyboardProc? _proc;
    private IntPtr _hookHandle = IntPtr.Zero;
    private bool _disposed;

    /// <summary>
    /// 記録中のイベント列に変更があったときに発火する。
    /// （KeyDown / KeyUp いずれのタイミングでも呼ばれる）
    /// </summary>
    public event EventHandler? EventsChanged;

    /// <summary>記録中かどうか。</summary>
    public bool IsRecording { get; private set; }

    /// <summary>
    /// システム側のショートカット動作を可能な範囲で抑止しようとするかどうか。
    /// true の場合、フックハンドラ内で 1 を返し、後続フックへの通知を行わない。
    /// </summary>
    public bool SuppressSystemShortcuts { get; set; } = true;

    /// <summary>
    /// 記録開始。既存の記録は破棄される。
    /// </summary>
    public void StartRecording()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(KeyRecordingService));
        if (IsRecording) return;

        lock (_sync)
        {
            _events.Clear();
        }

        _proc = HookCallback;
        using var curProcess = System.Diagnostics.Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule!;
        var hModule = GetModuleHandle(curModule.ModuleName);
        _hookHandle = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, hModule, 0);

        if (_hookHandle == IntPtr.Zero)
        {
            _proc = null;
            throw new InvalidOperationException("キーボードフックの設定に失敗しました。管理者権限やセキュリティソフトの影響を確認してください。");
        }

        IsRecording = true;
    }

    /// <summary>
    /// 記録を停止し、これまでに記録されたイベントを返す。
    /// </summary>
    public IReadOnlyList<RecordedKeyEvent> StopRecording()
    {
        if (!IsRecording)
        {
            return Array.Empty<RecordedKeyEvent>();
        }

        if (_hookHandle != IntPtr.Zero)
        {
            UnhookWindowsHookEx(_hookHandle);
            _hookHandle = IntPtr.Zero;
        }

        _proc = null;
        IsRecording = false;

        lock (_sync)
        {
            return _events.ToList();
        }
    }

    /// <summary>
    /// 現在蓄積されているイベント列のスナップショットを取得する。
    /// </summary>
    public IReadOnlyList<RecordedKeyEvent> GetEventsSnapshot()
    {
        lock (_sync)
        {
            return _events.ToList();
        }
    }

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode >= 0)
        {
            var msg = wParam.ToInt32();
            if (msg is WM_KEYDOWN or WM_KEYUP or WM_SYSKEYDOWN or WM_SYSKEYUP)
            {
                var keyStruct = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
                var key = (Keys)keyStruct.vkCode;
                var isKeyUp = msg is WM_KEYUP or WM_SYSKEYUP;

                var state = isKeyUp ? RecordedKeyState.Up : RecordedKeyState.Down;
                var isExtended = (keyStruct.flags & 0x01) != 0;

                var ev = new RecordedKeyEvent(key, state, isExtended);

                lock (_sync)
                {
                    _events.Add(ev);
                }

                // UI 側でリアルタイム表示を更新できるよう通知
                EventsChanged?.Invoke(this, EventArgs.Empty);

                if (SuppressSystemShortcuts)
                {
                    // システムへの伝播を抑止（完全には防げない場合あり）
                    return (IntPtr)1;
                }
            }
        }

        return CallNextHookEx(_hookHandle, nCode, wParam, lParam);
    }

    public void Dispose()
    {
        if (_disposed) return;
        StopRecording();
        _disposed = true;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KBDLLHOOKSTRUCT
    {
        public int vkCode;
        public int scanCode;
        public int flags;
        public int time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);
}

/// <summary>
/// 記録されたキーイベント 1 件分の情報。
/// </summary>
public readonly record struct RecordedKeyEvent(Keys Key, RecordedKeyState State, bool IsExtended);

public enum RecordedKeyState
{
    Down,
    Up
}


