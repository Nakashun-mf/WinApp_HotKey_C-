using System.Windows.Forms;

namespace WinApp_HotKey.Core;

/// <summary>
/// 一般的なアプリケーションのショートカットキー定義
/// </summary>
public static class CommonAppShortcuts
{
    public record AppShortcut(Keys Key, bool ModCtrl, bool ModAlt, bool ModShift, bool ModWin, string AppName, string Description);

    private static readonly List<AppShortcut> _shortcuts = new()
    {
        // Excel
        new(Keys.S, true, false, false, false, "Excel", "保存"),
        new(Keys.O, true, false, false, false, "Excel", "開く"),
        new(Keys.N, true, false, false, false, "Excel", "新規作成"),
        new(Keys.P, true, false, false, false, "Excel", "印刷"),
        new(Keys.C, true, false, false, false, "Excel", "コピー"),
        new(Keys.V, true, false, false, false, "Excel", "貼り付け"),
        new(Keys.X, true, false, false, false, "Excel", "切り取り"),
        new(Keys.Z, true, false, false, false, "Excel", "元に戻す"),
        new(Keys.Y, true, false, false, false, "Excel", "やり直し"),
        new(Keys.F, true, false, false, false, "Excel", "検索"),
        new(Keys.H, true, false, false, false, "Excel", "置換"),
        new(Keys.B, true, false, false, false, "Excel", "太字"),
        new(Keys.I, true, false, false, false, "Excel", "斜体"),
        new(Keys.U, true, false, false, false, "Excel", "下線"),
        new(Keys.A, true, false, false, false, "Excel", "すべて選択"),
        new(Keys.F12, false, false, false, false, "Excel", "名前を付けて保存"),

        // Word
        new(Keys.S, true, false, false, false, "Word", "保存"),
        new(Keys.O, true, false, false, false, "Word", "開く"),
        new(Keys.N, true, false, false, false, "Word", "新規作成"),
        new(Keys.P, true, false, false, false, "Word", "印刷"),
        new(Keys.C, true, false, false, false, "Word", "コピー"),
        new(Keys.V, true, false, false, false, "Word", "貼り付け"),
        new(Keys.X, true, false, false, false, "Word", "切り取り"),
        new(Keys.Z, true, false, false, false, "Word", "元に戻す"),
        new(Keys.Y, true, false, false, false, "Word", "やり直し"),
        new(Keys.F, true, false, false, false, "Word", "検索"),
        new(Keys.H, true, false, false, false, "Word", "置換"),
        new(Keys.B, true, false, false, false, "Word", "太字"),
        new(Keys.I, true, false, false, false, "Word", "斜体"),
        new(Keys.U, true, false, false, false, "Word", "下線"),
        new(Keys.A, true, false, false, false, "Word", "すべて選択"),
        new(Keys.F12, false, false, false, false, "Word", "名前を付けて保存"),

        // PowerPoint
        new(Keys.S, true, false, false, false, "PowerPoint", "保存"),
        new(Keys.O, true, false, false, false, "PowerPoint", "開く"),
        new(Keys.N, true, false, false, false, "PowerPoint", "新規作成"),
        new(Keys.P, true, false, false, false, "PowerPoint", "印刷"),
        new(Keys.C, true, false, false, false, "PowerPoint", "コピー"),
        new(Keys.V, true, false, false, false, "PowerPoint", "貼り付け"),
        new(Keys.X, true, false, false, false, "PowerPoint", "切り取り"),
        new(Keys.Z, true, false, false, false, "PowerPoint", "元に戻す"),
        new(Keys.Y, true, false, false, false, "PowerPoint", "やり直し"),
        new(Keys.F, true, false, false, false, "PowerPoint", "検索"),
        new(Keys.A, true, false, false, false, "PowerPoint", "すべて選択"),
        new(Keys.F5, false, false, false, false, "PowerPoint", "スライドショー開始"),

        // Visual Studio
        new(Keys.S, true, false, false, false, "Visual Studio", "保存"),
        new(Keys.O, true, false, false, false, "Visual Studio", "開く"),
        new(Keys.N, true, false, false, false, "Visual Studio", "新規作成"),
        new(Keys.C, true, false, false, false, "Visual Studio", "コピー"),
        new(Keys.V, true, false, false, false, "Visual Studio", "貼り付け"),
        new(Keys.X, true, false, false, false, "Visual Studio", "切り取り"),
        new(Keys.Z, true, false, false, false, "Visual Studio", "元に戻す"),
        new(Keys.Y, true, false, false, false, "Visual Studio", "やり直し"),
        new(Keys.F, true, false, false, false, "Visual Studio", "検索"),
        new(Keys.A, true, false, false, false, "Visual Studio", "すべて選択"),
        new(Keys.F5, false, false, false, false, "Visual Studio", "デバッグ開始"),
        new(Keys.F9, false, false, false, false, "Visual Studio", "ブレークポイントの切り替え"),
        new(Keys.F10, false, false, false, false, "Visual Studio", "ステップオーバー"),
        new(Keys.F11, false, false, false, false, "Visual Studio", "ステップイン"),
        new(Keys.F12, false, false, false, false, "Visual Studio", "定義へ移動"),

        // Visual Studio Code
        new(Keys.S, true, false, false, false, "VS Code", "保存"),
        new(Keys.O, true, false, false, false, "VS Code", "開く"),
        new(Keys.N, true, false, false, false, "VS Code", "新規ファイル"),
        new(Keys.C, true, false, false, false, "VS Code", "コピー"),
        new(Keys.V, true, false, false, false, "VS Code", "貼り付け"),
        new(Keys.X, true, false, false, false, "VS Code", "切り取り"),
        new(Keys.Z, true, false, false, false, "VS Code", "元に戻す"),
        new(Keys.Y, true, false, false, false, "VS Code", "やり直し"),
        new(Keys.F, true, false, false, false, "VS Code", "検索"),
        new(Keys.H, true, false, false, false, "VS Code", "置換"),
        new(Keys.A, true, false, false, false, "VS Code", "すべて選択"),
        new(Keys.P, true, false, false, false, "VS Code", "クイックオープン"),
        new(Keys.B, true, false, false, false, "VS Code", "サイドバーの切り替え"),
        new(Keys.K, true, false, false, false, "VS Code", "コマンドパレット"),

        // Chrome / Edge
        new(Keys.T, true, false, false, false, "Chrome/Edge", "新しいタブ"),
        new(Keys.W, true, false, false, false, "Chrome/Edge", "タブを閉じる"),
        new(Keys.R, true, false, false, false, "Chrome/Edge", "再読み込み"),
        new(Keys.F5, false, false, false, false, "Chrome/Edge", "再読み込み"),
        new(Keys.C, true, false, false, false, "Chrome/Edge", "コピー"),
        new(Keys.V, true, false, false, false, "Chrome/Edge", "貼り付け"),
        new(Keys.X, true, false, false, false, "Chrome/Edge", "切り取り"),
        new(Keys.A, true, false, false, false, "Chrome/Edge", "すべて選択"),
        new(Keys.F, true, false, false, false, "Chrome/Edge", "検索"),
        new(Keys.H, true, false, false, false, "Chrome/Edge", "履歴"),
        new(Keys.J, true, false, false, false, "Chrome/Edge", "ダウンロード"),
        new(Keys.L, true, false, false, false, "Chrome/Edge", "アドレスバーにフォーカス"),
        new(Keys.N, true, false, false, false, "Chrome/Edge", "新しいウィンドウ"),
        new(Keys.Tab, true, false, false, false, "Chrome/Edge", "次のタブ"),
        new(Keys.Tab, true, true, false, false, "Chrome/Edge", "前のタブ"),

        // Firefox
        new(Keys.T, true, false, false, false, "Firefox", "新しいタブ"),
        new(Keys.W, true, false, false, false, "Firefox", "タブを閉じる"),
        new(Keys.R, true, false, false, false, "Firefox", "再読み込み"),
        new(Keys.F5, false, false, false, false, "Firefox", "再読み込み"),
        new(Keys.C, true, false, false, false, "Firefox", "コピー"),
        new(Keys.V, true, false, false, false, "Firefox", "貼り付け"),
        new(Keys.X, true, false, false, false, "Firefox", "切り取り"),
        new(Keys.A, true, false, false, false, "Firefox", "すべて選択"),
        new(Keys.F, true, false, false, false, "Firefox", "検索"),
        new(Keys.N, true, false, false, false, "Firefox", "新しいウィンドウ"),

        // Notepad++
        new(Keys.S, true, false, false, false, "Notepad++", "保存"),
        new(Keys.O, true, false, false, false, "Notepad++", "開く"),
        new(Keys.N, true, false, false, false, "Notepad++", "新規作成"),
        new(Keys.C, true, false, false, false, "Notepad++", "コピー"),
        new(Keys.V, true, false, false, false, "Notepad++", "貼り付け"),
        new(Keys.X, true, false, false, false, "Notepad++", "切り取り"),
        new(Keys.Z, true, false, false, false, "Notepad++", "元に戻す"),
        new(Keys.Y, true, false, false, false, "Notepad++", "やり直し"),
        new(Keys.F, true, false, false, false, "Notepad++", "検索"),
        new(Keys.H, true, false, false, false, "Notepad++", "置換"),
        new(Keys.A, true, false, false, false, "Notepad++", "すべて選択"),

        // Windows システム
        new(Keys.R, false, false, false, true, "Windows", "ファイル名を指定して実行"),
        new(Keys.L, false, false, false, true, "Windows", "ロック"),
        new(Keys.D, false, false, false, true, "Windows", "デスクトップを表示"),
        new(Keys.E, false, false, false, true, "Windows", "エクスプローラーを開く"),
        new(Keys.Tab, false, false, false, true, "Windows", "タスクビュー"),
        new(Keys.I, false, false, false, true, "Windows", "設定を開く"),
        new(Keys.X, false, false, false, true, "Windows", "クイックリンクメニュー"),
    };

    /// <summary>
    /// 定義済みショートカットキーのリストを取得します
    /// </summary>
    public static IReadOnlyList<AppShortcut> GetShortcuts() => _shortcuts;

    /// <summary>
    /// 指定されたホットキー設定と一致するアプリショートカットを検索します
    /// </summary>
    public static List<AppShortcut> FindConflicts(Models.HotkeySetting setting)
    {
        return _shortcuts.Where(s =>
            s.Key == setting.Key &&
            s.ModCtrl == setting.ModCtrl &&
            s.ModAlt == setting.ModAlt &&
            s.ModShift == setting.ModShift &&
            s.ModWin == setting.ModWin
        ).ToList();
    }
}

