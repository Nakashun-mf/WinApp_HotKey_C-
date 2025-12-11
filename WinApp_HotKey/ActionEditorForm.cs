using System.Windows.Forms;
using WinApp_HotKey.Models;

namespace WinApp_HotKey;

public partial class ActionEditorForm : Form
{
    private HotkeyAction _working;
    public HotkeyAction? Result { get; private set; }

    public ActionEditorForm()
    {
        _working = new HotkeyAction { Type = HotkeyActionType.Text };
        InitializeComponent();
        PopulateType();
        Bind();
    }

    public ActionEditorForm(HotkeyAction source)
    {
        _working = Clone(source);
        InitializeComponent();
        PopulateType();
        Bind();
    }

    private void PopulateType()
    {
        cmbType.DataSource = Enum.GetValues(typeof(HotkeyActionType));
    }

    private void Bind()
    {
        cmbType.SelectedItem = _working.Type;
        txtSendKeys.Text = _working.Sequence ?? string.Empty;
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
        if (cmbType.SelectedItem is not HotkeyActionType type)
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
        if (cmbType.SelectedItem is not HotkeyActionType type)
        {
            MessageBox.Show(this, "アクション種類を選択してください。", "入力不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        _working.Type = type;
        _working.Sequence = txtSendKeys.Text;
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

    private static HotkeyAction Clone(HotkeyAction action)
    {
        return new HotkeyAction
        {
            Type = action.Type,
            Sequence = action.Sequence,
            Text = action.Text,
            DelayMs = action.DelayMs,
            Sequential = action.Sequential is null
                ? null
                : new SequentialNumberOptions
                {
                    Start = action.Sequential.Start,
                    Current = action.Sequential.Current,
                    Step = action.Sequential.Step,
                    PadWidth = action.Sequential.PadWidth,
                    Prefix = action.Sequential.Prefix,
                    Suffix = action.Sequential.Suffix
                }
        };
    }
}

