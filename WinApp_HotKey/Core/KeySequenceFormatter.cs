using System.Text;
using System.Windows.Forms;

namespace WinApp_HotKey.Core;

/// <summary>
/// RecordedKeyEvent の列から、人間向け表示用テキストと
/// SendKeys 形式のシーケンス文字列を生成するヘルパー。
/// </summary>
public static class KeySequenceFormatter
{
    private sealed record AggregateKey(Keys Key, bool Ctrl, bool Alt, bool Shift, bool Win);

    public static (string HumanReadable, string SendKeysSequence) Format(IReadOnlyList<RecordedKeyEvent> events)
    {
        if (events.Count == 0)
        {
            return (string.Empty, string.Empty);
        }

        var humanParts = new List<string>();
        var sendKeys = new StringBuilder();

        var ctrl = false;
        var alt = false;
        var shift = false;
        var win = false;

        foreach (var ev in events)
        {
            UpdateModifierState(ev, ref ctrl, ref alt, ref shift, ref win);

            if (ev.State != RecordedKeyState.Down)
            {
                continue;
            }

            if (IsModifierKey(ev.Key))
            {
                // 修飾キー単体の押下はトークンとしては扱わない
                continue;
            }

            var aggregate = new AggregateKey(ev.Key, ctrl, alt, shift, win);

            humanParts.Add(BuildHumanReadableToken(aggregate));
            AppendSendKeysToken(sendKeys, aggregate);
        }

        var humanText = string.Join(", ", humanParts.Where(p => !string.IsNullOrEmpty(p)));
        return (humanText, sendKeys.ToString());
    }

    private static void UpdateModifierState(RecordedKeyEvent ev, ref bool ctrl, ref bool alt, ref bool shift, ref bool win)
    {
        var isDown = ev.State == RecordedKeyState.Down;
        switch (ev.Key)
        {
            case Keys.LControlKey:
            case Keys.RControlKey:
            case Keys.ControlKey:
                ctrl = isDown;
                break;
            case Keys.LShiftKey:
            case Keys.RShiftKey:
            case Keys.ShiftKey:
                shift = isDown;
                break;
            case Keys.LMenu:
            case Keys.RMenu:
            case Keys.Menu:
                alt = isDown;
                break;
            case Keys.LWin:
            case Keys.RWin:
                win = isDown;
                break;
        }
    }

    private static bool IsModifierKey(Keys key)
    {
        return key is Keys.LControlKey or Keys.RControlKey or Keys.ControlKey
            or Keys.LShiftKey or Keys.RShiftKey or Keys.ShiftKey
            or Keys.LMenu or Keys.RMenu or Keys.Menu
            or Keys.LWin or Keys.RWin;
    }

    private static string BuildHumanReadableToken(AggregateKey aggregate)
    {
        var sb = new StringBuilder();
        if (aggregate.Ctrl) sb.Append("Ctrl+");
        if (aggregate.Alt) sb.Append("Alt+");
        if (aggregate.Shift) sb.Append("Shift+");
        if (aggregate.Win) sb.Append("Win+");

        sb.Append(aggregate.Key switch
        {
            Keys.Return => "Enter",
            Keys.Escape => "Esc",
            Keys.Tab => "Tab",
            Keys.Back => "Backspace",
            _ => aggregate.Key.ToString()
        });

        return sb.ToString();
    }

    private static void AppendSendKeysToken(StringBuilder sb, AggregateKey aggregate)
    {
        // Win は SendKeys で直接表現できないため、
        // 現状は無視し、人間向け表示にのみ反映する。

        if (aggregate.Ctrl) sb.Append("^");
        if (aggregate.Alt) sb.Append("%");
        if (aggregate.Shift) sb.Append("+");

        var keyToken = ToSendKeysToken(aggregate.Key);
        sb.Append(keyToken);
    }

    private static string ToSendKeysToken(Keys key)
    {
        // 文字キー
        if (key >= Keys.A && key <= Keys.Z)
        {
            return key.ToString();
        }

        if (key >= Keys.D0 && key <= Keys.D9)
        {
            // Keys.D0 -> '0' など
            var c = (char)('0' + (key - Keys.D0));
            return c.ToString();
        }

        // ファンクションキー
        if (key is >= Keys.F1 and <= Keys.F24)
        {
            return "{" + key + "}";
        }

        return key switch
        {
            Keys.Return => "{ENTER}",
            Keys.Escape => "{ESC}",
            Keys.Tab => "{TAB}",
            Keys.Back => "{BACKSPACE}",
            Keys.Space => " ",
            Keys.Left => "{LEFT}",
            Keys.Right => "{RIGHT}",
            Keys.Up => "{UP}",
            Keys.Down => "{DOWN}",
            Keys.Home => "{HOME}",
            Keys.End => "{END}",
            Keys.PageUp => "{PGUP}",
            Keys.PageDown => "{PGDN}",
            Keys.Insert => "{INSERT}",
            Keys.Delete => "{DELETE}",
            _ => "{" + key + "}"
        };
    }
}


