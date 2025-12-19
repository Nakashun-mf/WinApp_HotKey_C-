using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using WinApp_HotKey.Core;
using WinApp_HotKey.Models;

namespace WinApp_HotKey;

public partial class HotkeyEditorForm : Form
{
    private HotkeySetting _working;
    public HotkeySetting? Result { get; private set; }
    private ListViewItem? _draggedActionItem;
    private int? _insertLineY;
    private readonly List<HotkeySetting> _existingHotkeys;
    private readonly string? _editingHotkeyId; // 編集時は自分のIDを保持

    public HotkeyEditorForm(List<HotkeySetting>? existingHotkeys = null)
    {
        _working = new HotkeySetting();
        _existingHotkeys = existingHotkeys ?? new List<HotkeySetting>();
        _editingHotkeyId = null;
        InitializeComponent();
        PopulateKeys();
        BindToForm();
    }

    public HotkeyEditorForm(HotkeySetting source, List<HotkeySetting>? existingHotkeys = null)
    {
        _working = source.Clone();
        _existingHotkeys = existingHotkeys ?? new List<HotkeySetting>();
        _editingHotkeyId = source.Id; // 編集時は自分のIDを保持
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
        chkConfirm.Checked = _working.RequiresConfirmation;
        numLoopCount.Value = Math.Max(1, _working.LoopCount);
        numLoopDelay.Value = Math.Max(0, _working.LoopDelayMs);
        cmbKey.SelectedItem = _working.Key == Keys.None ? cmbKey.Items[0] : _working.Key;

        RefreshActions();
        // 初期状態でボタンの有効/無効を更新（選択がない状態）
        UpdateActionButtonStates();
    }

    private void RefreshActions()
    {
        listActions.Items.Clear();
        foreach (var action in _working.Actions)
        {
            var item = new ListViewItem(HotkeyFormatter.DescribeActionType(action.Type));
            item.SubItems.Add(HotkeyFormatter.DescribeAction(action));
            item.Tag = action;
            listActions.Items.Add(item);
        }
        // アクション一覧更新後、ボタンの有効/無効を更新
        UpdateActionButtonStates();
    }
    
    private void UpdateActionButtonStates()
    {
        var selectedCount = listActions.SelectedItems.Count;
        var singleSelection = selectedCount == 1;
        var hasSelection = selectedCount > 0;
        
        // 編集ボタンは単一選択時のみ有効
        btnEditAction.Enabled = singleSelection;
        // 削除ボタンは選択がある場合のみ有効
        btnRemoveAction.Enabled = hasSelection;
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
        // 複数選択時は編集不可
        if (listActions.SelectedItems.Count != 1) return;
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
        
        // 複数選択時はすべて削除
        var actionsToRemove = new List<HotkeyAction>();
        foreach (ListViewItem item in listActions.SelectedItems)
        {
            if (item.Tag is HotkeyAction action)
            {
                actionsToRemove.Add(action);
            }
        }
        
        foreach (var action in actionsToRemove)
        {
            _working.Actions.Remove(action);
        }
        
        RefreshActions();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        _working.Name = txtName.Text.Trim();
        _working.ModCtrl = chkCtrl.Checked;
        _working.ModAlt = chkAlt.Checked;
        _working.ModShift = chkShift.Checked;
        _working.ModWin = chkWin.Checked;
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

        // 同じキー組み合わせのホットキーが既に存在するかチェック（編集時は自分自身を除外）
        var duplicateResult = HotkeyDuplicateChecker.CheckDuplicate(_working, _existingHotkeys, _editingHotkeyId);
        
        if (duplicateResult.HasDuplicate)
        {
            var keyDescription = HotkeyFormatter.Describe(_working);
            MessageBox.Show(this, 
                $"同じキー組み合わせ（{keyDescription}）のホットキーが既に存在します。\n" +
                $"既存のホットキー: {duplicateResult.Duplicate!.Name}",
                "重複エラー", 
                MessageBoxButtons.OK, 
                MessageBoxIcon.Warning);
            return;
        }

        // 競合チェック
        using var tempManager = new HotkeyManager(this);
        var conflictChecker = new HotkeyConflictChecker(tempManager);
        var conflict = conflictChecker.CheckConflicts(_working);

        if (conflict.HasConflict)
        {
            var message = conflictChecker.BuildConflictMessage(_working, conflict);
            message = message.Replace("このホットキーを有効化しますか？", "このホットキーを登録しますか？");
            
            var result = MessageBox.Show(this, message, "競合警告", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }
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

    private void actionContextMenu_Opening(object? sender, CancelEventArgs e)
    {
        var selectedCount = listActions.SelectedItems.Count;
        var hasSelection = selectedCount > 0;
        var singleSelection = selectedCount == 1;

        // 複数選択時は編集と複製を無効化
        contextEditAction.Enabled = singleSelection;
        contextDeleteAction.Enabled = hasSelection;
        contextDuplicateAction.Enabled = singleSelection;

        // 上下移動の有効/無効を判定
        if (hasSelection)
        {
            var firstSelectedIndex = listActions.SelectedItems[0].Index;
            var lastSelectedIndex = listActions.SelectedItems[selectedCount - 1].Index;
            contextMoveUp.Enabled = firstSelectedIndex > 0;
            contextMoveDown.Enabled = lastSelectedIndex < listActions.Items.Count - 1;
        }
        else
        {
            contextMoveUp.Enabled = false;
            contextMoveDown.Enabled = false;
        }
    }

    private void contextAddAction_Click(object? sender, EventArgs e)
    {
        btnAddAction_Click(sender ?? this, e ?? EventArgs.Empty);
    }

    private void contextEditAction_Click(object? sender, EventArgs e)
    {
        btnEditAction_Click(sender ?? this, e ?? EventArgs.Empty);
    }

    private void contextDeleteAction_Click(object? sender, EventArgs e)
    {
        btnRemoveAction_Click(sender ?? this, e ?? EventArgs.Empty);
    }

    private void contextDuplicateAction_Click(object? sender, EventArgs e)
    {
        // 複数選択時は複製不可
        if (listActions.SelectedItems.Count != 1) return;
        var action = listActions.SelectedItems[0].Tag as HotkeyAction;
        if (action is null) return;

        // アクションを複製
        var duplicated = action.Clone();
        _working.Actions.Add(duplicated);
        RefreshActions();
        
        // 複製したアイテムを選択
        foreach (ListViewItem item in listActions.Items)
        {
            if (item.Tag == duplicated)
            {
                item.Selected = true;
                item.EnsureVisible();
                break;
            }
        }
    }

    private void contextMoveUp_Click(object? sender, EventArgs e)
    {
        if (listActions.SelectedItems.Count == 0) return;
        
        var selectedIndices = new List<int>();
        foreach (ListViewItem item in listActions.SelectedItems)
        {
            selectedIndices.Add(item.Index);
        }
        selectedIndices.Sort();
        
        // 最初の選択項目が先頭の場合は移動不可
        if (selectedIndices[0] == 0) return;
        
        // 選択されたアクションを上に移動
        foreach (var index in selectedIndices)
        {
            if (index > 0)
            {
                var action = _working.Actions[index];
                _working.Actions.RemoveAt(index);
                _working.Actions.Insert(index - 1, action);
            }
        }
        
        RefreshActions();
        
        // 選択状態を復元
        foreach (var index in selectedIndices)
        {
            if (index > 0 && index - 1 < listActions.Items.Count)
            {
                listActions.Items[index - 1].Selected = true;
            }
        }
    }

    private void contextMoveDown_Click(object? sender, EventArgs e)
    {
        if (listActions.SelectedItems.Count == 0) return;
        
        var selectedIndices = new List<int>();
        foreach (ListViewItem item in listActions.SelectedItems)
        {
            selectedIndices.Add(item.Index);
        }
        selectedIndices.Sort();
        selectedIndices.Reverse(); // 下から上に処理するため逆順に
        
        // 最後の選択項目が末尾の場合は移動不可
        if (selectedIndices[0] >= listActions.Items.Count - 1) return;
        
        // 選択されたアクションを下に移動
        foreach (var index in selectedIndices)
        {
            if (index < _working.Actions.Count - 1)
            {
                var action = _working.Actions[index];
                _working.Actions.RemoveAt(index);
                _working.Actions.Insert(index + 1, action);
            }
        }
        
        RefreshActions();
        
        // 選択状態を復元
        foreach (var index in selectedIndices)
        {
            if (index < listActions.Items.Count - 1 && index + 1 < listActions.Items.Count)
            {
                listActions.Items[index + 1].Selected = true;
            }
        }
    }

    private void listActions_ItemDrag(object? sender, ItemDragEventArgs e)
    {
        if (e.Item is ListViewItem item)
        {
            _draggedActionItem = item;
            _insertLineY = null;
            DoDragDrop(item, DragDropEffects.Move);
            ClearActionDragFeedback();
        }
    }

    private void listActions_DragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data != null && e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            e.Effect = DragDropEffects.Move;
        }
        else
        {
            e.Effect = DragDropEffects.None;
        }
    }

    private void listActions_DragOver(object? sender, DragEventArgs e)
    {
        if (e.Data != null && e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            e.Effect = DragDropEffects.Move;

            var point = listActions.PointToClient(new Point(e.X, e.Y));
            var hitTest = listActions.HitTest(point);
            
            if (hitTest.Item != null && hitTest.Item != _draggedActionItem)
            {
                var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
                var itemCenterY = itemBounds.Top + itemBounds.Height / 2;
                var insertAbove = point.Y < itemCenterY;

                _insertLineY = insertAbove ? itemBounds.Top : itemBounds.Bottom;

                hitTest.Item.Selected = true;

                actionDragIndicatorPanel.Visible = true;
                actionDragIndicatorPanel.Invalidate();
            }
            else if (hitTest.Item == null)
            {
                _insertLineY = null;
                actionDragIndicatorPanel.Visible = false;
                actionDragIndicatorPanel.Invalidate();
            }
        }
        else
        {
            e.Effect = DragDropEffects.None;
            ClearActionDragFeedback();
        }
    }

    private void listActions_DragDrop(object? sender, DragEventArgs e)
    {
        ClearActionDragFeedback();

        if (e.Data == null || !e.Data.GetDataPresent(typeof(ListViewItem)))
        {
            return;
        }

        var draggedItem = e.Data.GetData(typeof(ListViewItem)) as ListViewItem;
        if (draggedItem?.Tag is not HotkeyAction draggedAction)
        {
            return;
        }

        var point = listActions.PointToClient(new Point(e.X, e.Y));
        var hitTest = listActions.HitTest(point);
        if (hitTest.Item == null || hitTest.Item == draggedItem)
        {
            return;
        }

        var targetAction = hitTest.Item.Tag as HotkeyAction;
        if (targetAction == null)
        {
            return;
        }

        var draggedIndex = _working.Actions.IndexOf(draggedAction);
        var targetIndex = _working.Actions.IndexOf(targetAction);

        if (draggedIndex >= 0 && targetIndex >= 0 && draggedIndex != targetIndex)
        {
            var itemBounds = hitTest.Item.GetBounds(ItemBoundsPortion.Entire);
            var insertAbove = _insertLineY.HasValue && _insertLineY.Value == itemBounds.Top;
            
            _working.Actions.RemoveAt(draggedIndex);
            var newIndex = draggedIndex < targetIndex 
                ? (insertAbove ? targetIndex : targetIndex + 1)
                : (insertAbove ? targetIndex : targetIndex + 1);
            
            _working.Actions.Insert(newIndex, draggedAction);

            RefreshActions();
        }
    }

    private void listActions_DragLeave(object? sender, EventArgs e)
    {
        ClearActionDragFeedback();
    }

    private void actionDragIndicatorPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (_insertLineY.HasValue)
        {
            using var pen = new Pen(Color.FromArgb(0, 120, 215), 2);
            var x1 = actionDragIndicatorPanel.ClientRectangle.Left;
            var x2 = actionDragIndicatorPanel.ClientRectangle.Right;
            var screenPoint = listActions.PointToScreen(new Point(0, _insertLineY.Value));
            var panelPoint = actionDragIndicatorPanel.PointToClient(screenPoint);
            var y = panelPoint.Y;
            e.Graphics.DrawLine(pen, x1, y, x2, y);
        }
    }

    private void ClearActionDragFeedback()
    {
        _insertLineY = null;
        _draggedActionItem = null;
        actionDragIndicatorPanel.Visible = false;
        actionDragIndicatorPanel.Invalidate();
    }
    
    private void listActions_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateActionButtonStates();
    }
}

