using System.Windows.Forms;
using WinApp_HotKey.Models;
using WinApp_HotKey.Core;

namespace WinApp_HotKey;

public partial class ActionEditorForm : Form
{
    private HotkeyAction _working;
    public HotkeyAction? Result { get; private set; }
    private readonly KeyRecordingService _keyRecordingService = new();

    private sealed class ActionTypeItem
    {
        public HotkeyActionType Value { get; init; }
        public string Display { get; init; } = "";
    }

    public ActionEditorForm()
    {
        _working = new HotkeyAction { Type = HotkeyActionType.Text };
        InitializeComponent();
        PopulateType();
        Bind();
    }

    public ActionEditorForm(HotkeyAction source)
    {
        _working = source.Clone();
        InitializeComponent();
        PopulateType();
        Bind();
    }

    private void PopulateType()
    {
        // UI には日本語表示、内部値は列挙型のまま扱う
        cmbType.DisplayMember = nameof(ActionTypeItem.Display);
        cmbType.ValueMember = nameof(ActionTypeItem.Value);
        cmbType.DataSource = new[]
        {
            new ActionTypeItem { Value = HotkeyActionType.SendKeys,        Display = "キー送信 (SendKeys)" },
            new ActionTypeItem { Value = HotkeyActionType.Text,            Display = "テキスト入力" },
            new ActionTypeItem { Value = HotkeyActionType.SequentialNumber,Display = "連番入力" },
            new ActionTypeItem { Value = HotkeyActionType.Delay,           Display = "待機 (Delay)" }
        };
    }

    private void Bind()
    {
        cmbType.SelectedValue = _working.Type;
        txtSendKeys.Text = _working.Sequence ?? string.Empty;
        txtRecordedDisplay.Text = _working.DisplaySequence ?? string.Empty;
        txtText.Text = _working.Text ?? string.Empty;
        numDelay.Value = Math.Max(0, _working.DelayMs);
        if (_working.Sequential == null)
        {
            _working.Sequential = new SequentialNumberOptions();
        }
        numSeqStart.Value = _working.Sequential.Start;
        numSeqCurrent.Value = _working.Sequential.Current;
        numSeqStep.Value = _working.Sequential.Step;
        numSeqPad.Value = _working.Sequential.PadWidth;
        txtSeqPrefix.Text = _working.Sequential.Prefix;
        txtSeqSuffix.Text = _working.Sequential.Suffix;
        UpdatePanels();
    }

    private void UpdatePanels()
    {
        if (cmbType.SelectedValue is not HotkeyActionType type)
        {
            return;
        }

        pnlSendKeys.Visible = type == HotkeyActionType.SendKeys;
        pnlText.Visible = type == HotkeyActionType.Text;
        pnlSequential.Visible = type == HotkeyActionType.SequentialNumber;
        pnlDelay.Visible = type == HotkeyActionType.Delay;
    }

    private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        UpdatePanels();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (cmbType.SelectedValue is not HotkeyActionType type)
        {
            MessageBox.Show(this, "アクション種類を選択してください。", "入力不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _working.Type = type;
        _working.Sequence = txtSendKeys.Text;
        _working.DisplaySequence = string.IsNullOrWhiteSpace(txtRecordedDisplay.Text)
            ? null
            : txtRecordedDisplay.Text;
        _working.Text = txtText.Text;
        _working.DelayMs = (int)numDelay.Value;
        if (_working.Sequential is null)
        {
            _working.Sequential = new SequentialNumberOptions();
        }
        _working.Sequential.Start = (int)numSeqStart.Value;
        _working.Sequential.Current = (int)numSeqCurrent.Value;
        _working.Sequential.Step = (int)numSeqStep.Value;
        _working.Sequential.PadWidth = (int)numSeqPad.Value;
        _working.Sequential.Prefix = txtSeqPrefix.Text;
        _working.Sequential.Suffix = txtSeqSuffix.Text;

        // 初回実行位置を current に合わせる
        if (_working.Sequential.Current < _working.Sequential.Start)
        {
            _working.Sequential.Current = _working.Sequential.Start;
        }

        Result = _working;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void btnStartRecord_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_keyRecordingService.IsRecording)
            {
                return;
            }

            _keyRecordingService.SuppressSystemShortcuts = true;
            _keyRecordingService.StartRecording();
            _keyRecordingService.EventsChanged += KeyRecordingService_EventsChanged;
            btnStartRecord.Enabled = false;
            btnStopRecord.Enabled = true;
            txtRecordedDisplay.Text = "記録中... (このウィンドウをアクティブに保ってください)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "キー記録の開始に失敗しました。\n" + ex.Message,
                "記録エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnStopRecord_Click(object? sender, EventArgs e)
    {
        try
        {
            var events = _keyRecordingService.StopRecording();
            _keyRecordingService.EventsChanged -= KeyRecordingService_EventsChanged;
            btnStartRecord.Enabled = true;
            btnStopRecord.Enabled = false;

            var (human, sendKeys) = KeySequenceFormatter.Format(events);
            txtRecordedDisplay.Text = human;
            if (!string.IsNullOrWhiteSpace(sendKeys))
            {
                txtSendKeys.Text = sendKeys;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "キー記録の停止に失敗しました。\n" + ex.Message,
                "記録エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void KeyRecordingService_EventsChanged(object? sender, EventArgs e)
    {
        if (!IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action<object?, EventArgs>(KeyRecordingService_EventsChanged), sender, e);
            return;
        }

        var events = _keyRecordingService.GetEventsSnapshot();
        var (human, sendKeys) = KeySequenceFormatter.Format(events);
        txtRecordedDisplay.Text = human;
        if (!string.IsNullOrWhiteSpace(sendKeys))
        {
            txtSendKeys.Text = sendKeys;
        }
    }
}

