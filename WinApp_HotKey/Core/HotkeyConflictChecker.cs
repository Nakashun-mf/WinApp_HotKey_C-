using System.Text;
using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

/// <summary>
/// ホットキーの競合チェックと警告表示を担当するクラス
/// </summary>
public class HotkeyConflictChecker
{
    private readonly HotkeyManager _hotkeyManager;

    public HotkeyConflictChecker(HotkeyManager hotkeyManager)
    {
        _hotkeyManager = hotkeyManager;
    }

    /// <summary>
    /// 競合チェック結果
    /// </summary>
    public class ConflictResult
    {
        public bool HasSystemConflict { get; set; }
        public List<CommonAppShortcuts.AppShortcut> AppConflicts { get; set; } = new();
        public bool HasConflict => HasSystemConflict || AppConflicts.Count > 0;
    }

    /// <summary>
    /// ホットキーの競合をチェックします
    /// </summary>
    public ConflictResult CheckConflicts(HotkeySetting setting)
    {
        var result = new ConflictResult
        {
            HasSystemConflict = _hotkeyManager.CheckSystemConflict(setting),
            AppConflicts = HotkeyManager.CheckCommonAppShortcuts(setting)
        };
        return result;
    }

    /// <summary>
    /// 競合警告メッセージを構築します
    /// </summary>
    public string BuildConflictMessage(HotkeySetting setting, ConflictResult conflict)
    {
        var message = new StringBuilder();
        var keyDescription = HotkeyFormatter.Describe(setting);
        message.AppendLine($"このキー組み合わせ（{keyDescription}）は、以下のショートカットキーと競合する可能性があります：\n");

        if (conflict.HasSystemConflict)
        {
            message.AppendLine("・他のアプリケーションまたはWindowsシステムで既に使用されています\n");
        }

        if (conflict.AppConflicts.Count > 0)
        {
            foreach (var appConflict in conflict.AppConflicts)
            {
                message.AppendLine($"・{appConflict.AppName} の {appConflict.Description} で使用されています");
            }
            message.AppendLine();
        }

        message.AppendLine("このホットキーを有効化しますか？");
        return message.ToString();
    }

    /// <summary>
    /// 複数のホットキーの競合をチェックします
    /// </summary>
    public List<(HotkeySetting Hotkey, ConflictResult Conflict)> CheckMultipleConflicts(IEnumerable<HotkeySetting> hotkeys)
    {
        var results = new List<(HotkeySetting, ConflictResult)>();
        foreach (var hotkey in hotkeys)
        {
            var conflict = CheckConflicts(hotkey);
            if (conflict.HasConflict)
            {
                results.Add((hotkey, conflict));
            }
        }
        return results;
    }

    /// <summary>
    /// 複数のホットキーの競合警告メッセージを構築します
    /// </summary>
    public string BuildMultipleConflictMessage(List<(HotkeySetting Hotkey, ConflictResult Conflict)> conflicts)
    {
        var message = new StringBuilder();
        message.AppendLine("以下のホットキーは、ショートカットキーと競合する可能性があります：\n");

        foreach (var (hotkey, conflict) in conflicts)
        {
            var keyDescription = HotkeyFormatter.Describe(hotkey);
            message.AppendLine($"・{hotkey.Name} ({keyDescription})");

            if (conflict.HasSystemConflict)
            {
                message.AppendLine("  他のアプリケーションまたはWindowsシステムで既に使用されています");
            }

            if (conflict.AppConflicts.Count > 0)
            {
                foreach (var appConflict in conflict.AppConflicts)
                {
                    message.AppendLine($"  {appConflict.AppName} の {appConflict.Description} で使用されています");
                }
            }
            message.AppendLine();
        }

        message.AppendLine("これらのホットキーを有効化しますか？");
        return message.ToString();
    }
}

