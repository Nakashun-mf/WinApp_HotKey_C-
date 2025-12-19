using System.Text;
using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

/// <summary>
/// ホットキーの重複チェックと警告表示を担当するクラス
/// </summary>
public class HotkeyDuplicateChecker
{
    /// <summary>
    /// 重複チェック結果
    /// </summary>
    public class DuplicateResult
    {
        public HotkeySetting? Duplicate { get; set; }
        public bool HasDuplicate => Duplicate != null;
    }

    /// <summary>
    /// 単一のホットキーが既存のホットキーリストと重複しているかチェックします
    /// </summary>
    public static DuplicateResult CheckDuplicate(
        HotkeySetting setting,
        IEnumerable<HotkeySetting> existingHotkeys,
        string? excludeId = null)
    {
        var duplicate = existingHotkeys.FirstOrDefault(h =>
            h.Id != excludeId &&
            h.Enabled &&
            setting.HasSameKeyCombination(h));

        return new DuplicateResult { Duplicate = duplicate };
    }

    /// <summary>
    /// 複数のホットキーが既存のホットキーリストと重複しているかチェックします
    /// </summary>
    public static List<(HotkeySetting Target, HotkeySetting Duplicate)> CheckMultipleDuplicates(
        IEnumerable<HotkeySetting> targetHotkeys,
        IEnumerable<HotkeySetting> existingHotkeys)
    {
        var duplicates = new List<(HotkeySetting, HotkeySetting)>();
        var existingList = existingHotkeys.ToList();

        foreach (var target in targetHotkeys)
        {
            var duplicate = existingList.FirstOrDefault(h =>
                h.Id != target.Id &&
                h.Enabled &&
                target.HasSameKeyCombination(h));

            if (duplicate != null)
            {
                duplicates.Add((target, duplicate));
            }
        }

        return duplicates;
    }

    /// <summary>
    /// 選択されたホットキー同士の重複をチェックします
    /// </summary>
    public static List<IGrouping<string, HotkeySetting>> CheckInternalDuplicates(
        IEnumerable<HotkeySetting> selectedHotkeys)
    {
        return selectedHotkeys
            .GroupBy(h => $"{h.ModCtrl}_{h.ModAlt}_{h.ModShift}_{h.ModWin}_{h.Key}")
            .Where(g => g.Count() > 1)
            .ToList();
    }

    /// <summary>
    /// 単一重複の警告メッセージを構築します
    /// </summary>
    public static string BuildSingleDuplicateMessage(HotkeySetting setting, HotkeySetting duplicate)
    {
        var keyDescription = HotkeyFormatter.Describe(setting);
        return $"同じキー組み合わせ（{keyDescription}）のホットキーが既に有効です。\n" +
               $"既存のホットキー: {duplicate.Name}\n\n" +
               $"このホットキーを有効化しますか？\n" +
               $"（既存のホットキーは自動的に無効化されます）";
    }

    /// <summary>
    /// 内部重複（選択されたホットキー同士の重複）の警告メッセージを構築します
    /// </summary>
    public static string BuildInternalDuplicateMessage(List<IGrouping<string, HotkeySetting>> duplicateGroups)
    {
        var message = new StringBuilder();
        message.AppendLine("選択されたホットキーの中に、同じキー組み合わせのものが複数含まれています。\n");
        message.AppendLine("同じキー組み合わせのホットキーは、最初の1つだけが有効化されます。\n");

        foreach (var group in duplicateGroups)
        {
            var first = group.First();
            var keyDescription = HotkeyFormatter.Describe(first);
            message.AppendLine($"・{keyDescription}:");
            foreach (var hk in group)
            {
                message.AppendLine($"  - {hk.Name}");
            }
            message.AppendLine();
        }

        message.AppendLine("続行しますか？");
        return message.ToString();
    }

    /// <summary>
    /// 複数重複の警告メッセージを構築します
    /// </summary>
    public static string BuildMultipleDuplicateMessage(
        List<(HotkeySetting Target, HotkeySetting Duplicate)> duplicates)
    {
        var message = new StringBuilder();
        message.AppendLine("同じキー組み合わせのホットキーが既に有効です：\n");

        foreach (var (target, duplicate) in duplicates)
        {
            var keyDescription = HotkeyFormatter.Describe(target);
            message.AppendLine($"・{target.Name} ({keyDescription})");
            message.AppendLine($"  既存: {duplicate.Name}\n");
        }

        message.AppendLine("これらのホットキーを有効化しますか？\n");
        message.AppendLine("（既存のホットキーは自動的に無効化されます）");
        return message.ToString();
    }
}

