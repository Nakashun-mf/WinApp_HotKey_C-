using System.Windows.Forms;
using WinApp_HotKey.Core;
using WinApp_HotKey.Models;

namespace WinApp_HotKey;

public partial class HotkeyEditorForm : Form
{
    private HotkeySetting _working;
    public HotkeySetting? Result { get; private set; }

    public HotkeyEditorForm()
    {
        _working = new HotkeySetting();
        InitializeComponent();
        PopulateKeys();
        BindToForm();
    }

    public HotkeyEditorForm(HotkeySetting source)
    {
        _working = Clone(source);
        InitializeComponent();
        PopulateKeys();
        BindToForm();
    }

    private void PopulateKeys()
    {
        cmbKey.Items.Add(Keys.None);
        foreach (Keys key in Enum.GetValues(typeof(Keys)))
        {
            if ((int)key >= (int)Keys.A && (int)key <= (int)Keys.Z ||
                (int)key >= (int)Keys.D0 && (int)key <= (int)Keys.D9 ||
                key is Keys.F1 or Keys.F2 or Keys.F3 or Keys.F4 or Keys.F5 or Keys.F6 or Keys.F7 or Keys.F8 or Keys.F9 or Keys.F10 or Keys.F11 or Keys.F12 ||
                key is Keys.Up or Keys.Down or Keys.Left or Keys.Right ||
                key is Keys.Home or Keys.End or Keys.Insert or Keys.Delete || key is Keys.PageDown or Keys.PageUp)
            {
                cmbKey.Items.Add(key);
            }
        }
    }

    private void BindToForm()
    {
        txtName.Text = _working.Name;
        chkCtrl.Checked = _working.ModCtrl;
        chkAlt.Checked = _working.ModAlt;
        chkShift.Checked = _working.ModShift;
        chkWin.Checked = _working.ModWin;
        chkEnabled.Checked = _working.Enabled;
        chkConfirm.Checked = _working.RequiresConfirmation;
        numLoopCount.Value = Math.Max(1, _working.LoopCount);
        numLoopDelay.Value = Math.Max(0, _working.LoopDelayMs);
        cmbKey.SelectedItem = _working.Key == Keys.None ? cmbKey.Items[0] : _working.Key;

        RefreshActions();
    }

    private void RefreshActions()
    {
        listActions.Items.Clear();
        foreach (var action in _working.Actions)
        {
            var item = new ListViewItem(action.Type.ToString());
            item.SubItems.Add(BuildActionDetail(action));
            item.Tag = action;
            listActions.Items.Add(item);
        }
    }

    private static string BuildActionDetail(HotkeyAction action)
    {
        return action.Type switch
        {
            HotkeyActionType.SendKeys => action.Sequence ?? "",
            HotkeyActionType.Text => action.Text ?? "",
            HotkeyActionType.SequentialNumber => "連番入力",
            HotkeyActionType.Delay => $"{action.DelayMs} ms",
            _ => string.Empty
        };
    }

    private void btnAddAction_Click(object sender, EventArgs e)
    {
        var editor = new ActionEditorForm();
        if (editor.ShowDialog(this) == DialogResult.OK && editor.Result is not null)
        {
            _working.Actions.Add(editor.Result);
            RefreshActions();
        }
    }

    private void btnEditAction_Click(object sender, EventArgs e)
    {
        if (listActions.SelectedItems.Count == 0) return;
        var action = listActions.SelectedItems[0].Tag as HotkeyAction;
        if (action is null) return;

        var editor = new ActionEditorForm(action);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.Result is not null)
        {
            var idx = _working.Actions.IndexOf(action);
            if (idx >= 0)
            {
                _working.Actions[idx] = editor.Result;
            }
            RefreshActions();
        }
    }

    private void btnRemoveAction_Click(object sender, EventArgs e)
    {
        if (listActions.SelectedItems.Count == 0) return;
        var action = listActions.SelectedItems[0].Tag as HotkeyAction;
        if (action is null) return;
        _working.Actions.Remove(action);
        RefreshActions();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        _working.Name = txtName.Text.Trim();
        _working.ModCtrl = chkCtrl.Checked;
        _working.ModAlt = chkAlt.Checked;
        _working.ModShift = chkShift.Checked;
        _working.ModWin = chkWin.Checked;
        _working.Enabled = chkEnabled.Checked;
        _working.RequiresConfirmation = chkConfirm.Checked;
        _working.LoopCount = (int)numLoopCount.Value;
        _working.LoopDelayMs = (int)numLoopDelay.Value;
        _working.Key = cmbKey.SelectedItem is Keys key ? key : Keys.None;

        if (_working.Key == Keys.None)
        {
            MessageBox.Show(this, "キーを選択してください。", "入力不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_working.Actions.Count == 0)
        {
            MessageBox.Show(this, "アクションを1件以上追加してください。", "入力不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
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

    private static HotkeySetting Clone(HotkeySetting source)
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
            Actions = source.Actions.Select(CloneAction).ToList()
        };
    }

    private static HotkeyAction CloneAction(HotkeyAction action)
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

