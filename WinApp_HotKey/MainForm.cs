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

    private void btnSave_Click(object sender, EventArgs e)
    {
        SaveSettings();
        ShowStatus("保存しました", false);
    }

    private void btnReload_Click(object sender, EventArgs e)
    {
        LoadSettings();
        BindToUi();

        // 再読込後もセッションは停止状態に戻す
        _hotkeySessionActive = false;
        _settings.HotkeysEnabled = false;

        ApplyHotkeys();
        UpdateSessionUi();
        ShowStatus("設定を再読込しました", false);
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
        if (e.Item.Tag is not HotkeySetting hk) return;
        hk.Enabled = e.Item.Checked;
        e.Item.SubItems[3].Text = hk.Enabled ? "ON" : "OFF";
        ApplyHotkeys();
        SaveSettings();
    }

    private void listHotkeys_DoubleClick(object sender, EventArgs e)
    {
        if (listHotkeys.SelectedItems.Count == 0) return;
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
        btnAdd.Enabled = canEdit;
        btnEdit.Enabled = canEdit;
        btnRemove.Enabled = canEdit;
        btnSave.Enabled = canEdit;
        btnReload.Enabled = canEdit;
    }

    private void UpdateTrayToggleText()
    {
        trayToggleMenuItem.Text = _settings.HotkeysEnabled ? "ホットキーを無効化" : "ホットキーを有効化";
        trayToggleMenuItem.Checked = _settings.HotkeysEnabled;
    }
}
