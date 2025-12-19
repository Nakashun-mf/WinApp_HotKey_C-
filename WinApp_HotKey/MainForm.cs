using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WinApp_HotKey.Core;
using WinApp_HotKey.Models;

namespace WinApp_HotKey;

public partial class MainForm : Form
{
    private readonly SettingsService _settingsService;
    private readonly HotkeyManager _hotkeyManager;
    private readonly HotkeyExecutionService _executionService = new();
    private AppSettings _settings = new();
    private bool _isBindingList;
    private bool _hotkeySessionActive;
    private bool _isCheckboxClick;

    public MainForm()
    {
        InitializeComponent();
        _settingsService = new SettingsService(Path.Combine(AppContext.BaseDirectory, "config", "hotkeys.json"));
        _hotkeyManager = new HotkeyManager(this);
        trayIcon.Icon = SystemIcons.Application;

        _hotkeyManager.HotkeyTriggered += HandleHotkeyTriggered;
        _executionService.ExecutionFailed += (_, ex) => ShowStatus($"実行エラー: {ex.Message}", true);
        _executionService.ExecutionCompleted += (_, _) => ShowStatus("実行完了", false);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        LoadSettings();

        // 起動時は必ずセッション無効状態から開始する
        _hotkeySessionActive = false;
        _settings.HotkeysEnabled = false;

        BindToUi();
        ApplyHotkeys();
        UpdateSessionUi();
    }

    private void LoadSettings()
    {
        _settings = _settingsService.Load();
        if (_settings.Hotkeys.Count == 0)
        {
            _settings.Hotkeys.Add(CreateSampleHotkey());
        }
    }

    private void SaveSettings()
    {
        _settingsService.Save(_settings);
    }

    private void BindToUi()
    {
        _isBindingList = true;
        listHotkeys.Items.Clear();
        foreach (var hk in _settings.Hotkeys)
        {
            listHotkeys.Items.Add(CreateListItem(hk));
        }
        _isBindingList = false;
    }

    private ListViewItem CreateListItem(HotkeySetting hk)
    {
        var item = new ListViewItem(hk.Name);
        item.SubItems.Add(HotkeyFormatter.Describe(hk));
        item.SubItems.Add(HotkeyFormatter.DescribeActions(hk));
        item.SubItems.Add(hk.Enabled ? "ON" : "OFF");
        item.Tag = hk;
        item.Checked = hk.Enabled;
        return item;
    }

    private void ApplyHotkeys()
    {
        _hotkeyManager.Apply(_settings.Hotkeys, _settings.HotkeysEnabled);
        ShowStatus(_settings.HotkeysEnabled ? "ホットキー有効" : "ホットキー無効", false);
        UpdateTrayToggleText();
    }

    private void HandleHotkeyTriggered(object? sender, HotkeySetting e)
    {
        if (!_settings.HotkeysEnabled || !e.Enabled)
        {
            return;
        }

        if (e.RequiresConfirmation)
        {
            var confirm = MessageBox.Show(this, $"{e.Name} を実行しますか？", "確認", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (confirm != DialogResult.OK) return;
        }

        _executionService.Execute(e, () =>
        {
            // 連番のカウンタ更新を保存
            SaveSettings();
        });
    }

    protected override void WndProc(ref Message m)
    {
        if (_hotkeyManager.HandleWndProc(ref m))
        {
            return;
        }
        base.WndProc(ref m);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var editor = new HotkeyEditorForm();
        if (editor.ShowDialog(this) == DialogResult.OK && editor.Result is not null)
        {
            _settings.Hotkeys.Add(editor.Result);
            BindToUi();
            ApplyHotkeys();
            SaveSettings();
        }
    }

    private void btnEdit_Click(object sender, EventArgs e)
    {
        var selected = GetSelectedHotkey();
        if (selected is null) return;

        // 編集ダイアログを開いたときに、一覧のチェック状態（有効/無効）が
        // 意図せず変わらないよう、元の状態を保持しておく
        var originalEnabled = selected.Enabled;

        var editor = new HotkeyEditorForm(selected);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.Result is not null)
        {
            var index = _settings.Hotkeys.FindIndex(h => h.Id == selected.Id);
            if (index >= 0)
            {
                // 編集時は一覧側の有効/無効状態を優先し、ダイアログ内での
                // Enabled 変更は反映しないことで、ダブルクリック編集時に
                // チェックが外れてしまう現象を防ぐ
                editor.Result.Enabled = originalEnabled;
                _settings.Hotkeys[index] = editor.Result;
            }
            BindToUi();
            ApplyHotkeys();
            SaveSettings();
        }
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        var selected = GetSelectedHotkey();
        if (selected is null) return;

        _settings.Hotkeys.RemoveAll(h => h.Id == selected.Id);
        BindToUi();
        ApplyHotkeys();
        SaveSettings();
    }

    private HotkeySetting? GetSelectedHotkey()
    {
        if (listHotkeys.SelectedItems.Count == 0) return null;
        return listHotkeys.SelectedItems[0].Tag as HotkeySetting;
    }

    private void ShowStatus(string text, bool isError)
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => ShowStatus(text, isError)));
            return;
        }

        lblStatus.Text = text;
        lblStatus.ForeColor = isError ? Color.Firebrick : Color.FromArgb(64, 64, 64);
    }

    private void listHotkeys_ItemChecked(object sender, ItemCheckedEventArgs e)
    {
        if (_isBindingList) return;
        
        // チェックボックス領域外のクリックによる変更を防ぐ
        if (!_isCheckboxClick)
        {
            // チェック状態を元に戻す
            if (e.Item.Tag is HotkeySetting hk)
            {
                _isBindingList = true;
                e.Item.Checked = hk.Enabled;
                _isBindingList = false;
            }
            return;
        }
        
        // チェックボックス領域内のクリックのみ処理
        if (e.Item.Tag is not HotkeySetting setting) return;
        setting.Enabled = e.Item.Checked;
        e.Item.SubItems[3].Text = setting.Enabled ? "ON" : "OFF";
        ApplyHotkeys();
        SaveSettings();
        
        // フラグをリセット
        _isCheckboxClick = false;
    }

    private void listHotkeys_MouseDown(object sender, MouseEventArgs e)
    {
        // チェックボックス領域内のクリックかどうかを判定
        // MouseDownはItemCheckedより先に発火するため、より確実
        _isCheckboxClick = false;
        
        if (e.Button == MouseButtons.Left)
        {
            var hitTest = listHotkeys.HitTest(e.Location);
            if (hitTest.Item != null)
            {
                // チェックボックスの領域は通常、アイテムの左端から約20ピクセル以内
                var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
                // チェックボックス領域を正確に判定（左端から20ピクセル以内、かつアイテムの上端から下端まで）
                if (e.X >= itemBounds.Left && e.X <= itemBounds.Left + 20 &&
                    e.Y >= itemBounds.Top && e.Y <= itemBounds.Bottom)
                {
                    _isCheckboxClick = true;
                }
            }
        }
    }

    private void listHotkeys_DoubleClick(object sender, EventArgs e)
    {
        if (listHotkeys.SelectedItems.Count == 0) return;

        // ダブルクリック位置がチェックボックス領域の場合は無視
        var mousePos = listHotkeys.PointToClient(Control.MousePosition);
        var hitTest = listHotkeys.HitTest(mousePos);
        if (hitTest.Item != null)
        {
            var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
            // チェックボックス領域（左端から20ピクセル以内）の場合は何もしない
            if (mousePos.X >= itemBounds.Left && mousePos.X <= itemBounds.Left + 20 &&
                mousePos.Y >= itemBounds.Top && mousePos.Y <= itemBounds.Bottom)
            {
                return;
            }
        }

        // 行領域のダブルクリックのみ編集ダイアログを開く
        // ダブルクリック時は、チェック状態を変更せずに編集ダイアログを開く
        // ItemCheckedイベントが先に発火する可能性があるため、チェック状態を元に戻す
        var item = listHotkeys.SelectedItems[0];
        if (item.Tag is HotkeySetting hk)
        {
            _isBindingList = true;
            item.Checked = hk.Enabled;
            _isBindingList = false;
        }

        // チェックボックスフラグをリセット（ダブルクリックではチェックを変更しない）
        _isCheckboxClick = false;

        btnEdit_Click(sender, e);
    }

    private HotkeySetting CreateSampleHotkey()
    {
        return new HotkeySetting
        {
            Name = "例: Ctrl+Alt+V → 連番入力",
            Key = Keys.V,
            ModCtrl = true,
            ModAlt = true,
            Actions = new List<HotkeyAction>
            {
                new HotkeyAction
                {
                    Type = HotkeyActionType.SequentialNumber,
                    Sequential = new SequentialNumberOptions
                    {
                        Start = 1,
                        Current = 1,
                        Step = 1,
                        PadWidth = 0,
                        Prefix = "",
                        Suffix = ""
                    }
                }
            }
        };
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        if (_hotkeySessionActive)
        {
            return;
        }

        _hotkeySessionActive = true;
        _settings.HotkeysEnabled = true;
        ApplyHotkeys();
        SaveSettings();
        UpdateSessionUi();
        ShowStatus("ホットキーを開始しました", false);
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        if (!_hotkeySessionActive && !_settings.HotkeysEnabled)
        {
            return;
        }

        _hotkeySessionActive = false;
        _settings.HotkeysEnabled = false;
        ApplyHotkeys();
        SaveSettings();
        UpdateSessionUi();
        ShowStatus("ホットキーを終了しました", false);
    }

    private void trayToggleMenuItem_Click(object sender, EventArgs e)
    {
        if (_settings.HotkeysEnabled)
        {
            btnStop_Click(sender, e);
        }
        else
        {
            btnStart_Click(sender, e);
        }
    }

    private void trayOpenMenuItem_Click(object sender, EventArgs e)
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void trayExitMenuItem_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void menuImport_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "設定ファイルをインポート",
            Filter = "JSON ファイル (*.json)|*.json|すべてのファイル (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(dialog.FileName);
            var imported = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json);
            if (imported is null)
            {
                ShowStatus("インポートに失敗しました: ファイル形式が不正です", true);
                return;
            }

            _settings = imported;

            // インポート後はセッション無効状態から開始する
            _hotkeySessionActive = false;
            _settings.HotkeysEnabled = false;

            BindToUi();
            ApplyHotkeys();
            UpdateSessionUi();
            SaveSettings();
            ShowStatus("設定をインポートしました", false);
        }
        catch (Exception ex)
        {
            ShowStatus($"インポートに失敗しました: {ex.Message}", true);
        }
    }

    private void menuExport_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "設定ファイルをエクスポート",
            Filter = "JSON ファイル (*.json)|*.json|すべてのファイル (*.*)|*.*",
            FileName = "hotkeys.json"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(_settings, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)
            {
                WriteIndented = true
            });
            File.WriteAllText(dialog.FileName, json);
            ShowStatus("設定をエクスポートしました", false);
        }
        catch (Exception ex)
        {
            ShowStatus($"エクスポートに失敗しました: {ex.Message}", true);
        }
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _hotkeyManager.Dispose();
        trayIcon.Visible = false;
    }

    private void MainForm_Resize(object sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            ShowStatus("トレイに格納しました", false);
        }
    }

    private void UpdateSessionUi()
    {
        // ホットキー有効中は設定の編集系操作をすべて無効化し、
        // 停止中のみ編集できるようにする
        var canEdit = !_settings.HotkeysEnabled;

        btnStart.Enabled = !_settings.HotkeysEnabled;
        btnStop.Enabled = _settings.HotkeysEnabled;

        listHotkeys.Enabled = canEdit;
        listHotkeys.AllowDrop = canEdit; // ドラッグアンドドロップも編集可能時のみ
        btnAdd.Enabled = canEdit;
        btnEdit.Enabled = canEdit;
        btnRemove.Enabled = canEdit;
        menuImport.Enabled = canEdit;
        // エクスポートは常に許可
        menuExport.Enabled = true;
    }

    private void UpdateTrayToggleText()
    {
        trayToggleMenuItem.Text = _settings.HotkeysEnabled ? "ホットキーを無効化" : "ホットキーを有効化";
        trayToggleMenuItem.Checked = _settings.HotkeysEnabled;
    }

    private void listContextMenu_Opening(object? sender, CancelEventArgs e)
    {
        var canEdit = !_settings.HotkeysEnabled;
        var hasSelection = listHotkeys.SelectedItems.Count > 0;
        var selected = GetSelectedHotkey();

        contextAdd.Enabled = canEdit;
        contextEdit.Enabled = canEdit && hasSelection;
        contextDelete.Enabled = canEdit && hasSelection;
        contextToggleEnable.Enabled = hasSelection;
        contextDuplicate.Enabled = canEdit && hasSelection;

        if (selected != null)
        {
            contextToggleEnable.Text = selected.Enabled ? "無効化(&D)" : "有効化(&E)";
        }
    }

    private void contextAdd_Click(object? sender, EventArgs e)
    {
        btnAdd_Click(sender, e);
    }

    private void contextEdit_Click(object? sender, EventArgs e)
    {
        btnEdit_Click(sender, e);
    }

    private void contextDelete_Click(object? sender, EventArgs e)
    {
        btnRemove_Click(sender, e);
    }

    private void contextToggleEnable_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedHotkey();
        if (selected is null) return;

        var item = listHotkeys.SelectedItems[0];
        _isBindingList = true;
        item.Checked = !item.Checked;
        _isBindingList = false;
        selected.Enabled = item.Checked;
        item.SubItems[3].Text = selected.Enabled ? "ON" : "OFF";
        ApplyHotkeys();
        SaveSettings();
    }

    private void contextDuplicate_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedHotkey();
        if (selected is null) return;

        var duplicated = selected.Clone();
        duplicated.Id = Guid.NewGuid().ToString();
        duplicated.Name = selected.Name + "（コピー）";
        duplicated.Enabled = false; // 複製時は無効状態で追加

        _settings.Hotkeys.Add(duplicated);
        BindToUi();
        ApplyHotkeys();
        SaveSettings();
        ShowStatus("ホットキーを複製しました", false);
    }

    private void listHotkeys_ItemDrag(object? sender, ItemDragEventArgs e)
    {
        if (!_settings.HotkeysEnabled && e.Item is ListViewItem item)
        {
            DoDragDrop(item, DragDropEffects.Move);
        }
    }

    private void listHotkeys_DragEnter(object? sender, DragEventArgs e)
    {
        if (!_settings.HotkeysEnabled && e.Data != null && e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            e.Effect = DragDropEffects.Move;
        }
        else
        {
            e.Effect = DragDropEffects.None;
        }
    }

    private void listHotkeys_DragOver(object? sender, DragEventArgs e)
    {
        if (!_settings.HotkeysEnabled && e.Data != null && e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            e.Effect = DragDropEffects.Move;

            // ドロップ位置の視覚的フィードバック
            var point = listHotkeys.PointToClient(new Point(e.X, e.Y));
            var hitTest = listHotkeys.HitTest(point);
            if (hitTest.Item != null)
            {
                hitTest.Item.Selected = true;
            }
        }
        else
        {
            e.Effect = DragDropEffects.None;
        }
    }

    private void listHotkeys_DragDrop(object? sender, DragEventArgs e)
    {
        if (_settings.HotkeysEnabled) return;

        if (e.Data == null || !e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            return;
        }

        var draggedItem = e.Data.GetData(typeof(ListViewItem)) as ListViewItem;
        if (draggedItem?.Tag is not HotkeySetting draggedHotkey)
        {
            return;
        }

        var point = listHotkeys.PointToClient(new Point(e.X, e.Y));
        var hitTest = listHotkeys.HitTest(point);
        if (hitTest.Item == null || hitTest.Item == draggedItem)
        {
            return;
        }

        var targetHotkey = hitTest.Item.Tag as HotkeySetting;
        if (targetHotkey == null)
        {
            return;
        }

        // ホットキーの順序を変更
        var draggedIndex = _settings.Hotkeys.FindIndex(h => h.Id == draggedHotkey.Id);
        var targetIndex = _settings.Hotkeys.FindIndex(h => h.Id == targetHotkey.Id);

        if (draggedIndex >= 0 && targetIndex >= 0 && draggedIndex != targetIndex)
        {
            _settings.Hotkeys.RemoveAt(draggedIndex);
            var newIndex = draggedIndex < targetIndex ? targetIndex : targetIndex + 1;
            _settings.Hotkeys.Insert(newIndex, draggedHotkey);

            BindToUi();
            SaveSettings();
            ShowStatus("ホットキーの順序を変更しました", false);
        }
    }

    private void menuExit_Click(object? sender, EventArgs e)
    {
        trayExitMenuItem_Click(sender, e);
    }

    private void menuHelpUsage_Click(object? sender, EventArgs e)
    {
        var message = @"HotKey アプリケーションの使い方

【基本操作】
1. 「追加」ボタンまたは右クリックメニューから新しいホットキーを追加
2. 「開始」ボタンでホットキーを有効化
3. 登録したショートカットキーを押すとアクションが実行されます

【ホットキーの編集】
- 一覧でホットキーを選択して「編集」ボタンをクリック
- または、行をダブルクリックして編集ダイアログを開く
- 右クリックメニューからも編集可能

【有効/無効の切り替え】
- チェックボックスをクリックして個別に有効/無効を切り替え
- 右クリックメニューからも切り替え可能

【順序の変更】
- ホットキーをドラッグアンドドロップで順序を変更できます

【設定の保存】
- 設定は自動的に config/hotkeys.json に保存されます
- 「ファイル」メニューからインポート/エクスポートが可能

【注意事項】
- ホットキー有効中は編集操作はできません
- 危険な操作には実行前確認を設定してください";

        MessageBox.Show(this, message, "使い方", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void menuHelpAbout_Click(object? sender, EventArgs e)
    {
        var message = @"HotKey

Windows 全体で使えるホットキー常駐ツール

任意のショートカットキーに、キー送信・定型テキスト・連番入力・遅延・ループなどのアクションを組み合わせたマクロを割り当てられます。

バージョン: 1.0.0";

        MessageBox.Show(this, message, "バージョン情報", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
