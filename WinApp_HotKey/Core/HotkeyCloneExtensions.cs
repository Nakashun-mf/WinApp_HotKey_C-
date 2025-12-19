using WinApp_HotKey.Models;

namespace WinApp_HotKey.Core;

/// <summary>
/// モデルオブジェクト（ホットキー設定・アクションなど）のクローン処理を集約したヘルパー。
/// フォーム側からの防御的コピーで利用する。
/// </summary>
public static class HotkeyCloneExtensions
{
    public static SequentialNumberOptions Clone(this SequentialNumberOptions source)
    {
        return new SequentialNumberOptions
        {
            Start = source.Start,
            Current = source.Current,
            Step = source.Step,
            PadWidth = source.PadWidth,
            Prefix = source.Prefix,
            Suffix = source.Suffix
        };
    }

    public static HotkeyAction Clone(this HotkeyAction source)
    {
        return new HotkeyAction
        {
            Type = source.Type,
            Sequence = source.Sequence,
            DisplaySequence = source.DisplaySequence,
            Text = source.Text,
            DelayMs = source.DelayMs,
            Sequential = source.Sequential is null ? null : source.Sequential.Clone()
        };
    }

    public static HotkeySetting Clone(this HotkeySetting source)
    {
        return new HotkeySetting
        {
            Id = source.Id,
            Name = source.Name,
            Key = source.Key,
            ModAlt = source.ModAlt,
            ModCtrl = source.ModCtrl,
            ModShift = source.ModShift,
            ModWin = source.ModWin,
            Enabled = source.Enabled,
            RequiresConfirmation = source.RequiresConfirmation,
            LoopCount = source.LoopCount,
            LoopDelayMs = source.LoopDelayMs,
            Actions = source.Actions.Select(a => a.Clone()).ToList()
        };
    }

    /// <summary>
    /// 2つのホットキー設定が同じキー組み合わせ（Key + 修飾キー）を持つかどうかを判定します。
    /// </summary>
    public static bool HasSameKeyCombination(this HotkeySetting a, HotkeySetting b)
    {
        return a.Key == b.Key &&
               a.ModCtrl == b.ModCtrl &&
               a.ModAlt == b.ModAlt &&
               a.ModShift == b.ModShift &&
               a.ModWin == b.ModWin;
    }
}


