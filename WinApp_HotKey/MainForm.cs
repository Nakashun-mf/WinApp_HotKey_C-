using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using WinApp_HotKey.Core;
using WinApp_HotKey.Models;

namespace WinApp_HotKey;

// マウスイベントを透過するPanel
public class TransparentPanel : Panel
{
    private const int WM_NCHITTEST = 0x0084;
    private const int HTTRANSPARENT = -1;

    public TransparentPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCHITTEST)
        {
            m.Result = (IntPtr)HTTRANSPARENT;
            return;
        }
        base.WndProc(ref m);
    }
}

public partial class MainForm : Form
{
    private readonly SettingsService _settingsService;
    private readonly HotkeyManager _hotkeyManager;
    private readonly HotkeyExecutionService _executionService = new();
    private readonly HotkeyConflictChecker _conflictChecker;
    private AppSettings _settings = new();
    private bool _isBindingList;
    private bool _hotkeySessionActive;
    private bool _isCheckboxClick;
    private ListViewItem? _draggedItem;
    private int? _insertLineY; // 挿入位置を示す線のY座標（nullの場合は線を描画しない）

    public MainForm()
    {
        InitializeComponent();
        _settingsService = new SettingsService(Path.Combine(AppContext.BaseDirectory, "config", "hotkeys.json"));
        _hotkeyManager = new HotkeyManager(this);
        _conflictChecker = new HotkeyConflictChecker(_hotkeyManager);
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

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var editor = new HotkeyEditorForm(_settings.Hotkeys);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.Result is not null)
        {
            _settings.Hotkeys.Add(editor.Result);
            BindToUi();
            ApplyHotkeys();
            SaveSettings();
        }
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        // 複数選択時は編集不可
        if (listHotkeys.SelectedItems.Count != 1) return;
        var selected = GetSelectedHotkey();
        if (selected is null) return;

        // 編集ダイアログを開いたときに、一覧のチェック状態（有効/無効）が
        // 意図せず変わらないよう、元の状態を保持しておく
        var originalEnabled = selected.Enabled;

        var editor = new HotkeyEditorForm(selected, _settings.Hotkeys);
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

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (listHotkeys.SelectedItems.Count == 0) return;
        
        // 複数選択時はすべて削除
        var idsToRemove = new List<string>();
        foreach (ListViewItem item in listHotkeys.SelectedItems)
        {
            if (item.Tag is HotkeySetting hk)
            {
                idsToRemove.Add(hk.Id);
            }
        }
        
        _settings.Hotkeys.RemoveAll(h => idsToRemove.Contains(h.Id));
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
        
        // 有効化しようとした場合のみチェック
        if (e.Item.Checked && !setting.Enabled)
        {
            if (!HandleEnableHotkey(setting, e.Item))
            {
                return; // ユーザーがキャンセルした場合
            }
        }
        
        setting.Enabled = e.Item.Checked;
        UpdateHotkeyItemUi(e.Item, setting);
        ApplyHotkeys();
        SaveSettings();
        
        // フラグをリセット
        _isCheckboxClick = false;
    }

    /// <summary>
    /// ホットキーの有効化を処理します（重複チェック・競合チェックを含む）
    /// </summary>
    private bool HandleEnableHotkey(HotkeySetting setting, ListViewItem item)
    {
        // 重複チェック
        var duplicateResult = HotkeyDuplicateChecker.CheckDuplicate(setting, _settings.Hotkeys, setting.Id);
        if (duplicateResult.HasDuplicate)
        {
            var message = HotkeyDuplicateChecker.BuildSingleDuplicateMessage(setting, duplicateResult.Duplicate!);
            var result = MessageBox.Show(this, message, "重複警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.No)
            {
                CancelItemCheck(item);
                return false;
            }
            
            // 既存のホットキーを無効化
            DisableHotkeyInUi(duplicateResult.Duplicate!);
        }

        // 競合チェック
        var conflict = _conflictChecker.CheckConflicts(setting);
        if (conflict.HasConflict)
        {
            var message = _conflictChecker.BuildConflictMessage(setting, conflict);
            var result = MessageBox.Show(this, message, "競合警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (result == DialogResult.No)
            {
                CancelItemCheck(item);
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// アイテムのチェック状態をキャンセルします
    /// </summary>
    private void CancelItemCheck(ListViewItem item)
    {
        _isBindingList = true;
        item.Checked = false;
        _isBindingList = false;
    }

    /// <summary>
    /// ホットキーのUI表示を更新します
    /// </summary>
    private void UpdateHotkeyItemUi(ListViewItem item, HotkeySetting setting)
    {
        item.SubItems[3].Text = setting.Enabled ? "ON" : "OFF";
    }

    /// <summary>
    /// 指定されたホットキーをUI上で無効化します
    /// </summary>
    private void DisableHotkeyInUi(HotkeySetting hotkey)
    {
        hotkey.Enabled = false;
        foreach (ListViewItem item in listHotkeys.Items)
        {
            if (item.Tag is HotkeySetting hk && hk.Id == hotkey.Id)
            {
                _isBindingList = true;
                item.Checked = false;
                item.SubItems[3].Text = "OFF";
                _isBindingList = false;
                break;
            }
        }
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
        // 複数選択時は編集不可
        if (listHotkeys.SelectedItems.Count != 1) return;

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
    
    private void listHotkeys_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateButtonStates();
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

    private void trayExitMenuItem_Click(object? sender, EventArgs e)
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
        
        // 選択状態に応じてボタンの有効/無効を更新
        UpdateButtonStates();
    }
    
    private void UpdateButtonStates()
    {
        var canEdit = !_settings.HotkeysEnabled;
        var selectedCount = listHotkeys.SelectedItems.Count;
        var singleSelection = selectedCount == 1;
        var hasSelection = selectedCount > 0;
        
        // 編集ボタンは単一選択時のみ有効（かつ編集可能な場合）
        btnEdit.Enabled = canEdit && singleSelection;
        // 削除ボタンは選択がある場合のみ有効（かつ編集可能な場合）
        btnRemove.Enabled = canEdit && hasSelection;
    }

    private void UpdateTrayToggleText()
    {
        trayToggleMenuItem.Text = _settings.HotkeysEnabled ? "ホットキーを無効化" : "ホットキーを有効化";
        trayToggleMenuItem.Checked = _settings.HotkeysEnabled;
    }

    private void listContextMenu_Opening(object? sender, CancelEventArgs e)
    {
        var canEdit = !_settings.HotkeysEnabled;
        var selectedCount = listHotkeys.SelectedItems.Count;
        var hasSelection = selectedCount > 0;
        var singleSelection = selectedCount == 1;
        var selected = GetSelectedHotkey();

        contextAdd.Enabled = canEdit;
        // 複数選択時は編集と複製を無効化
        contextEdit.Enabled = canEdit && singleSelection;
        contextDelete.Enabled = canEdit && hasSelection;
        contextToggleEnable.Enabled = hasSelection;
        contextDuplicate.Enabled = canEdit && singleSelection;

        // 複数選択時は、すべてが有効かどうかでメニューテキストを決定
        if (hasSelection)
        {
            if (selectedCount > 1)
            {
                var allEnabled = true;
                foreach (ListViewItem item in listHotkeys.SelectedItems)
                {
                    if (item.Tag is HotkeySetting hk && !hk.Enabled)
                    {
                        allEnabled = false;
                        break;
                    }
                }
                contextToggleEnable.Text = allEnabled ? "無効化(&D)" : "有効化(&E)";
            }
            else if (selected != null)
            {
                contextToggleEnable.Text = selected.Enabled ? "無効化(&D)" : "有効化(&E)";
            }
        }
    }

    private void contextAdd_Click(object? sender, EventArgs e)
    {
        btnAdd_Click(sender, e);
    }

    private void contextEdit_Click(object? sender, EventArgs e)
    {
        // 複数選択時は編集不可
        if (listHotkeys.SelectedItems.Count != 1) return;
        btnEdit_Click(sender, e);
    }

    private void contextDelete_Click(object? sender, EventArgs e)
    {
        btnRemove_Click(sender, e);
    }

    private void contextToggleEnable_Click(object? sender, EventArgs e)
    {
        if (listHotkeys.SelectedItems.Count == 0) return;

        var newState = DetermineNewToggleState();
        
        if (newState)
        {
            if (!HandleMultipleEnableHotkeys())
            {
                return; // ユーザーがキャンセルした場合
            }
        }

        ApplyToggleStateToSelectedItems(newState);
        ApplyHotkeys();
        SaveSettings();
    }

    /// <summary>
    /// 選択されたアイテムの新しいトグル状態を決定します
    /// </summary>
    private bool DetermineNewToggleState()
    {
        // すべてが有効の場合は無効化、それ以外は有効化
        var allEnabled = true;
        foreach (ListViewItem item in listHotkeys.SelectedItems)
        {
            if (item.Tag is HotkeySetting hk && !hk.Enabled)
            {
                allEnabled = false;
                break;
            }
        }
        return !allEnabled;
    }

    /// <summary>
    /// 複数のホットキーの有効化を処理します（重複チェック・競合チェックを含む）
    /// </summary>
    private bool HandleMultipleEnableHotkeys()
    {
        var selectedHotkeys = GetSelectedDisabledHotkeys();
        if (selectedHotkeys.Count == 0) return true;

        // 選択されたホットキー同士の重複をチェック
        var duplicateGroups = HotkeyDuplicateChecker.CheckInternalDuplicates(selectedHotkeys);
        if (duplicateGroups.Count > 0)
        {
            var message = HotkeyDuplicateChecker.BuildInternalDuplicateMessage(duplicateGroups);
            var result = MessageBox.Show(this, message, "重複警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return false;
            }
        }

        // 有効化対象のホットキーを決定（内部重複を除外）
        var hotkeysToEnable = GetHotkeysToEnable(selectedHotkeys);

        // 既存のホットキーとの重複をチェック
        var duplicates = HotkeyDuplicateChecker.CheckMultipleDuplicates(hotkeysToEnable, _settings.Hotkeys);
        if (duplicates.Count > 0)
        {
            var message = HotkeyDuplicateChecker.BuildMultipleDuplicateMessage(duplicates);
            var result = MessageBox.Show(this, message, "重複警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return false;
            }

            // 既存のホットキーを無効化
            foreach (var (_, duplicate) in duplicates)
            {
                DisableHotkeyInUi(duplicate);
            }
        }

        // 競合チェック
        var conflicts = _conflictChecker.CheckMultipleConflicts(hotkeysToEnable);
        if (conflicts.Count > 0)
        {
            var message = _conflictChecker.BuildMultipleConflictMessage(conflicts);
            var result = MessageBox.Show(this, message, "競合警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 選択された無効なホットキーを取得します
    /// </summary>
    private List<HotkeySetting> GetSelectedDisabledHotkeys()
    {
        var selectedHotkeys = new List<HotkeySetting>();
        foreach (ListViewItem item in listHotkeys.SelectedItems)
        {
            if (item.Tag is HotkeySetting hk && !hk.Enabled)
            {
                selectedHotkeys.Add(hk);
            }
        }
        return selectedHotkeys;
    }

    /// <summary>
    /// 有効化対象のホットキーを取得します（内部重複を除外）
    /// </summary>
    private List<HotkeySetting> GetHotkeysToEnable(List<HotkeySetting> selectedHotkeys)
    {
        var hotkeysToEnable = new List<HotkeySetting>();
        var processedKeys = new HashSet<string>();

        foreach (var hk in selectedHotkeys)
        {
            var keyCombination = $"{hk.ModCtrl}_{hk.ModAlt}_{hk.ModShift}_{hk.ModWin}_{hk.Key}";
            
            if (!processedKeys.Contains(keyCombination))
            {
                processedKeys.Add(keyCombination);
                hotkeysToEnable.Add(hk);
            }
        }

        return hotkeysToEnable;
    }

    /// <summary>
    /// 選択されたアイテムにトグル状態を適用します
    /// </summary>
    private void ApplyToggleStateToSelectedItems(bool newState)
    {
        _isBindingList = true;
        foreach (ListViewItem item in listHotkeys.SelectedItems)
        {
            if (item.Tag is HotkeySetting hk)
            {
                item.Checked = newState;
                hk.Enabled = newState;
                UpdateHotkeyItemUi(item, hk);
            }
        }
        _isBindingList = false;
    }

    private void contextDuplicate_Click(object? sender, EventArgs e)
    {
        // 複数選択時は複製不可
        if (listHotkeys.SelectedItems.Count != 1) return;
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
            _draggedItem = item;
            _insertLineY = null;
            DoDragDrop(item, DragDropEffects.Move);
            // ドラッグ終了後に視覚的フィードバックをクリア
            ClearDragFeedback();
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
            
            if (hitTest.Item != null && hitTest.Item != _draggedItem)
            {
                // アイテムの上/下のどちらに挿入されるかを判定
                var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
                var itemCenterY = itemBounds.Top + itemBounds.Height / 2;
                var insertAbove = point.Y < itemCenterY;

                // 挿入位置の線のY座標を計算（ListViewのクライアント座標系）
                _insertLineY = insertAbove ? itemBounds.Top : itemBounds.Bottom;

                // 選択状態を更新
                hitTest.Item.Selected = true;

                // インジケーターパネルを表示して再描画
                dragIndicatorPanel.Visible = true;
                dragIndicatorPanel.Invalidate();
            }
            else if (hitTest.Item == null)
            {
                // アイテムの外にマウスがある場合は線を非表示
                _insertLineY = null;
                dragIndicatorPanel.Visible = false;
                dragIndicatorPanel.Invalidate();
            }
        }
        else
        {
            e.Effect = DragDropEffects.None;
            ClearDragFeedback();
        }
    }

    private void listHotkeys_DragDrop(object? sender, DragEventArgs e)
    {
        if (_settings.HotkeysEnabled) return;

        // 視覚的フィードバックをクリア
        ClearDragFeedback();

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
            // 挿入位置を正確に計算（_insertLineYから判定）
            var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
            var insertAbove = _insertLineY.HasValue && _insertLineY.Value == itemBounds.Top;
            
            _settings.Hotkeys.RemoveAt(draggedIndex);
            var newIndex = draggedIndex < targetIndex 
                ? (insertAbove ? targetIndex : targetIndex + 1)
                : (insertAbove ? targetIndex : targetIndex + 1);
            
            _settings.Hotkeys.Insert(newIndex, draggedHotkey);

            BindToUi();
            SaveSettings();
            ShowStatus("ホットキーの順序を変更しました", false);
        }
    }

    private void listHotkeys_DragLeave(object? sender, EventArgs e)
    {
        // ドラッグがリストビューの外に出た場合、視覚的フィードバックをクリア
        ClearDragFeedback();
    }

    private void dragIndicatorPanel_Paint(object? sender, PaintEventArgs e)
    {
        // 挿入位置を示す線を描画
        if (_insertLineY.HasValue)
        {
            using var pen = new Pen(Color.FromArgb(0, 120, 215), 2); // 青色の太い線
            var x1 = dragIndicatorPanel.ClientRectangle.Left;
            var x2 = dragIndicatorPanel.ClientRectangle.Right;
            // ListViewのクライアント座標をスクリーン座標に変換し、Panelのクライアント座標に変換
            var screenPoint = listHotkeys.PointToScreen(new Point(0, _insertLineY.Value));
            var panelPoint = dragIndicatorPanel.PointToClient(screenPoint);
            var y = panelPoint.Y;
            e.Graphics.DrawLine(pen, x1, y, x2, y);
        }
    }

    private void ClearDragFeedback()
    {
        _insertLineY = null;
        _draggedItem = null;
        dragIndicatorPanel.Visible = false;
        dragIndicatorPanel.Invalidate();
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
