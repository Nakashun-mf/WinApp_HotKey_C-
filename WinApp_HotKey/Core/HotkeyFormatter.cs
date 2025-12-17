using System.Text;
using System.Windows.Forms;
using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

public static class HotkeyFormatter
{
    public static string Describe(HotkeySetting setting)
    {
        var sb = new StringBuilder();
        if (setting.ModCtrl) sb.Append("Ctrl+");
        if (setting.ModAlt) sb.Append("Alt+");
        if (setting.ModShift) sb.Append("Shift+");
        if (setting.ModWin) sb.Append("Win+");
        sb.Append(setting.Key == Keys.None ? "(未設定)" : setting.Key.ToString());
        return sb.ToString();
    }

    public static string DescribeActions(HotkeySetting setting)
    {
        var parts = new List<string>();
        foreach (var action in setting.Actions)
        {
            parts.Add(DescribeAction(action));
        }
        var joined = string.Join(" → ", parts);
        if (setting.LoopCount > 1)
        {
            joined += $" ×{setting.LoopCount}";
        }
        return joined;
    }

    public static string DescribeActionType(HotkeyActionType type)
    {
        return type switch
        {
            HotkeyActionType.SendKeys => "キー送信 (SendKeys)",
            HotkeyActionType.Text => "テキスト入力",
            HotkeyActionType.SequentialNumber => "連番入力",
            HotkeyActionType.Delay => "待機 (Delay)",
            _ => type.ToString()
        };
    }

    public static string DescribeAction(HotkeyAction action)
    {
        return action.Type switch
        {
            HotkeyActionType.SendKeys => action.DisplaySequence ?? action.Sequence ?? "",
            HotkeyActionType.Text => TrimPreview(action.Text),
            HotkeyActionType.SequentialNumber => "連番入力",
            HotkeyActionType.Delay => $"{action.DelayMs} ms",
            _ => string.Empty
        };
    }

    private static string TrimPreview(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Length <= 12 ? text : text[..12] + "...";
    }
}

