using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace WinApp_HotKey.Models;

public enum HotkeyActionType
{
    SendKeys,
    Text,
    SequentialNumber,
    Delay
}

public class HotkeyAction
{
    public HotkeyActionType Type { get; set; }

    /// <summary>SendKeys 用のシーケンス（Ctrl+V なら ^v 等）</summary>
    public string? Sequence { get; set; }

    /// <summary>
    /// 人間向けのキー列表示（例: Ctrl+Shift+S, Enter）。
    /// 記録機能などで生成され、一覧や編集画面の表示に使用される。
    /// 未設定の場合は Sequence をフォールバックとして使用する。
    /// </summary>
    public string? DisplaySequence { get; set; }

    /// <summary>定型テキスト入力内容</summary>
    public string? Text { get; set; }

    /// <summary>連番入力用オプション</summary>
    public SequentialNumberOptions? Sequential { get; set; }

    /// <summary>遅延ミリ秒</summary>
    [DefaultValue(0)]
    public int DelayMs { get; set; }
}

public class SequentialNumberOptions
{
    public int Start { get; set; } = 1;
    public int Current { get; set; } = 1;
    public int Step { get; set; } = 1;
    public int PadWidth { get; set; } = 0;
    public string Prefix { get; set; } = string.Empty;
    public string Suffix { get; set; } = string.Empty;
}

public class HotkeySetting
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "New Hotkey";
    public Keys Key { get; set; } = Keys.None;
    public bool ModCtrl { get; set; }
    public bool ModAlt { get; set; }
    public bool ModShift { get; set; }
    public bool ModWin { get; set; }
    public bool Enabled { get; set; } = true;
    public bool RequiresConfirmation { get; set; }
    public int LoopCount { get; set; } = 1;
    public int LoopDelayMs { get; set; }
    public List<HotkeyAction> Actions { get; set; } = new();
}

public class AppSettings
{
    public bool HotkeysEnabled { get; set; } = true;
    public List<HotkeySetting> Hotkeys { get; set; } = new();
}

