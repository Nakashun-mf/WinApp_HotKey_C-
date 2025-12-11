using System.Text;
using System.Windows.Forms;
using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

public class HotkeyExecutionService
{
    public event EventHandler<Exception>? ExecutionFailed;
    public event EventHandler? ExecutionCompleted;

    public void Execute(HotkeySetting setting, Action? afterPersist = null)
    {
        // SendKeys は STA が必要なので専用スレッドで実行する
        var thread = new Thread(() =>
        {
            try
            {
                RunSequence(setting);
                afterPersist?.Invoke();
                ExecutionCompleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                ExecutionFailed?.Invoke(this, ex);
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
    }

    private void RunSequence(HotkeySetting setting)
    {
        var loop = Math.Max(1, setting.LoopCount);
        for (int i = 0; i < loop; i++)
        {
            foreach (var action in setting.Actions)
            {
                ExecuteAction(action);
            }

            if (setting.LoopDelayMs > 0 && i < loop - 1)
            {
                Thread.Sleep(setting.LoopDelayMs);
            }
        }
    }

    private void ExecuteAction(HotkeyAction action)
    {
        switch (action.Type)
        {
            case HotkeyActionType.SendKeys:
                if (!string.IsNullOrWhiteSpace(action.Sequence))
                {
                    SendKeys.SendWait(action.Sequence);
                }
                break;
            case HotkeyActionType.Text:
                if (!string.IsNullOrEmpty(action.Text))
                {
                    SendKeys.SendWait(EscapeText(action.Text));
                }
                break;
            case HotkeyActionType.SequentialNumber:
                if (action.Sequential is null)
                {
                    break;
                }
                var current = action.Sequential.Current;
                var text = BuildSequentialText(action.Sequential);
                SendKeys.SendWait(text);
                action.Sequential.Current = current + action.Sequential.Step;
                break;
            case HotkeyActionType.Delay:
                if (action.DelayMs > 0)
                {
                    Thread.Sleep(action.DelayMs);
                }
                break;
        }
    }

    private static string BuildSequentialText(SequentialNumberOptions options)
    {
        var number = options.Current;
        var numberText = options.PadWidth > 0
            ? number.ToString(new string('0', options.PadWidth))
            : number.ToString();
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(options.Prefix)) sb.Append(options.Prefix);
        sb.Append(numberText);
        if (!string.IsNullOrEmpty(options.Suffix)) sb.Append(options.Suffix);
        return EscapeText(sb.ToString());
    }

    private static string EscapeText(string text)
    {
        // SendKeys 用に特殊文字をエスケープ
        return text
            .Replace("{", "{{")
            .Replace("}", "}}")
            .Replace("+", "{+}")
            .Replace("^", "{^}")
            .Replace("%", "{%}");
    }
}

