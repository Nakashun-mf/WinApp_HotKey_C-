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
            parts.Add(action.Type switch
            {
                HotkeyActionType.SendKeys => $"Keys:{action.Sequence}",
                HotkeyActionType.Text => $"Text:{TrimPreview(action.Text)}",
                HotkeyActionType.SequentialNumber => "Seq#",
                HotkeyActionType.Delay => $"Delay:{action.DelayMs}ms",
                _ => "Action"
            });
        }
        var joined = string.Join(" → ", parts);
        if (setting.LoopCount > 1)
        {
            joined += $" ×{setting.LoopCount}";
        }
        return joined;
    }

    private static string TrimPreview(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return text.Length <= 12 ? text : text[..12] + "...";
    }
}

