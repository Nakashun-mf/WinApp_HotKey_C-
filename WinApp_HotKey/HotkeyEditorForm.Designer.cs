using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinApp_HotKey;

partial class HotkeyEditorForm
{
    private IContainer components = null!;
    private TextBox txtName = null!;
    private CheckBox chkCtrl = null!;
    private CheckBox chkAlt = null!;
    private CheckBox chkShift = null!;
    private CheckBox chkWin = null!;
    private ComboBox cmbKey = null!;
    private CheckBox chkConfirm = null!;
    private NumericUpDown numLoopCount = null!;
    private NumericUpDown numLoopDelay = null!;
    private ListView listActions = null!;
    private ColumnHeader colActionType = null!;
    private ColumnHeader colActionDetail = null!;
    private Button btnAddAction = null!;
    private Button btnEditAction = null!;
    private Button btnRemoveAction = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Label lblHotkey = null!;
    private Label lblLoop = null!;
    private Label lblLoopDelay = null!;
    private Label lblActions = null!;
    private Label lblName = null!;
    private ContextMenuStrip actionContextMenu = null!;
    private ToolStripMenuItem contextAddAction = null!;
    private ToolStripMenuItem contextEditAction = null!;
    private ToolStripMenuItem contextDeleteAction = null!;
    private ToolStripMenuItem contextDuplicateAction = null!;
    private ToolStripSeparator contextSeparator1 = null!;
    private ToolStripMenuItem contextMoveUp = null!;
    private ToolStripMenuItem contextMoveDown = null!;
    private Panel actionDragIndicatorPanel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new Container();
        this.txtName = new TextBox();
        this.chkCtrl = new CheckBox();
        this.chkAlt = new CheckBox();
        this.chkShift = new CheckBox();
        this.chkWin = new CheckBox();
        this.cmbKey = new ComboBox();
        this.chkConfirm = new CheckBox();
        this.numLoopCount = new NumericUpDown();
        this.numLoopDelay = new NumericUpDown();
        this.listActions = new ListView();
        this.colActionType = new ColumnHeader();
        this.colActionDetail = new ColumnHeader();
        this.btnAddAction = new Button();
        this.btnEditAction = new Button();
        this.btnRemoveAction = new Button();
        this.btnOk = new Button();
        this.btnCancel = new Button();
        this.lblHotkey = new Label();
        this.lblLoop = new Label();
        this.lblLoopDelay = new Label();
        this.lblActions = new Label();
        this.lblName = new Label();
        this.actionContextMenu = new ContextMenuStrip(this.components);
        this.contextAddAction = new ToolStripMenuItem();
        this.contextEditAction = new ToolStripMenuItem();
        this.contextDeleteAction = new ToolStripMenuItem();
        this.contextDuplicateAction = new ToolStripMenuItem();
        this.contextSeparator1 = new ToolStripSeparator();
        this.contextMoveUp = new ToolStripMenuItem();
        this.contextMoveDown = new ToolStripMenuItem();
        this.actionDragIndicatorPanel = new TransparentPanel();
        this.actionContextMenu.SuspendLayout();
        this.actionDragIndicatorPanel.SuspendLayout();
        ((ISupportInitialize)this.numLoopCount).BeginInit();
        ((ISupportInitialize)this.numLoopDelay).BeginInit();
        this.SuspendLayout();
        // 
        // txtName
        // 
        this.txtName.Location = new Point(90, 10);
        this.txtName.Name = "txtName";
        this.txtName.PlaceholderText = "ホットキーの名前";
        this.txtName.Size = new Size(296, 25);
        this.txtName.TabIndex = 0;
        // 
        // chkCtrl
        // 
        this.chkCtrl.AutoSize = true;
        // 「ホットキー」ラベルとの間隔をとるため少し下に配置
        this.chkCtrl.Location = new Point(90, 45);
        this.chkCtrl.Name = "chkCtrl";
        this.chkCtrl.Size = new Size(50, 25);
        this.chkCtrl.TabIndex = 2;
        this.chkCtrl.Text = "Ctrl";
        this.chkCtrl.UseVisualStyleBackColor = true;
        // 
        // chkAlt
        // 
        this.chkAlt.AutoSize = true;
        this.chkAlt.Location = new Point(140, 45);
        this.chkAlt.Name = "chkAlt";
        this.chkAlt.Size = new Size(50, 25);
        this.chkAlt.TabIndex = 3;
        this.chkAlt.Text = "Alt";
        this.chkAlt.UseVisualStyleBackColor = true;
        // 
        // chkShift
        // 
        this.chkShift.AutoSize = true;
        this.chkShift.Location = new Point(190, 45);
        this.chkShift.Name = "chkShift";
        this.chkShift.Size = new Size(50, 25);
        this.chkShift.TabIndex = 4;
        this.chkShift.Text = "Shift";
        this.chkShift.UseVisualStyleBackColor = true;
        // 
        // chkWin
        // 
        this.chkWin.AutoSize = true;
        this.chkWin.Location = new Point(240, 45);
        this.chkWin.Name = "chkWin";
        this.chkWin.Size = new Size(50, 25);
        this.chkWin.TabIndex = 5;
        this.chkWin.Text = "Win";
        this.chkWin.UseVisualStyleBackColor = true;
        // 
        // cmbKey
        // 
        this.cmbKey.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbKey.FormattingEnabled = true;
        this.cmbKey.Location = new Point(290, 40);
        this.cmbKey.Name = "cmbKey";
        this.cmbKey.Size = new Size(80, 25);
        this.cmbKey.TabIndex = 6;
        // 
        // chkConfirm
        // 
        this.chkConfirm.AutoSize = true;
        this.chkConfirm.Location = new Point(24, 350);
        this.chkConfirm.Name = "chkConfirm";
        this.chkConfirm.Size = new Size(152, 30);
        this.chkConfirm.TabIndex = 13;
        this.chkConfirm.Text = "実行前に確認する";
        this.chkConfirm.UseVisualStyleBackColor = true;
        // 
        // numLoopCount
        // 
        this.numLoopCount.Location = new Point(130, 75);
        this.numLoopCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        this.numLoopCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numLoopCount.Name = "numLoopCount";
        this.numLoopCount.Size = new Size(100, 30);
        this.numLoopCount.TabIndex = 7;
        this.numLoopCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // numLoopDelay
        // 
        this.numLoopDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        this.numLoopDelay.Location = new Point(130, 105);
        this.numLoopDelay.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        this.numLoopDelay.Name = "numLoopDelay";
        this.numLoopDelay.Size = new Size(100, 30);
        this.numLoopDelay.TabIndex = 8;
        // 
        // listActions
        // 
        this.listActions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.listActions.Columns.AddRange(new ColumnHeader[] { this.colActionType, this.colActionDetail });
        this.listActions.FullRowSelect = true;
        this.listActions.HideSelection = false;
        this.listActions.Location = new Point(24, 180);
        this.listActions.MultiSelect = true;
        this.listActions.AllowDrop = true;
        this.listActions.Name = "listActions";
        this.listActions.Size = new Size(360, 160);
        this.listActions.TabIndex = 9;
        this.listActions.UseCompatibleStateImageBehavior = false;
        this.listActions.View = View.Details;
        this.listActions.ContextMenuStrip = this.actionContextMenu;
        this.listActions.DoubleClick += new EventHandler(this.btnEditAction_Click);
        this.listActions.ItemDrag += new ItemDragEventHandler(this.listActions_ItemDrag);
        this.listActions.DragEnter += new DragEventHandler(this.listActions_DragEnter);
        this.listActions.DragOver += new DragEventHandler(this.listActions_DragOver);
        this.listActions.DragDrop += new DragEventHandler(this.listActions_DragDrop);
        this.listActions.DragLeave += new EventHandler(this.listActions_DragLeave);
        this.listActions.SelectedIndexChanged += new EventHandler(this.listActions_SelectedIndexChanged);
        // 
        // actionDragIndicatorPanel
        // 
        this.actionDragIndicatorPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.actionDragIndicatorPanel.BackColor = Color.Transparent;
        this.actionDragIndicatorPanel.Location = new Point(24, 180);
        this.actionDragIndicatorPanel.Name = "actionDragIndicatorPanel";
        this.actionDragIndicatorPanel.Size = new Size(360, 160);
        this.actionDragIndicatorPanel.TabIndex = 21;
        this.actionDragIndicatorPanel.Visible = false;
        this.actionDragIndicatorPanel.Paint += new PaintEventHandler(this.actionDragIndicatorPanel_Paint);
        // 
        // actionContextMenu
        // 
        this.actionContextMenu.Items.AddRange(new ToolStripItem[] {
            this.contextAddAction,
            this.contextEditAction,
            this.contextDeleteAction,
            new ToolStripSeparator(),
            this.contextDuplicateAction,
            this.contextSeparator1,
            this.contextMoveUp,
            this.contextMoveDown});
        this.actionContextMenu.Name = "actionContextMenu";
        this.actionContextMenu.Size = new Size(181, 164);
        this.actionContextMenu.Opening += new CancelEventHandler(this.actionContextMenu_Opening);
        // 
        // contextAddAction
        // 
        this.contextAddAction.Name = "contextAddAction";
        this.contextAddAction.Size = new Size(180, 22);
        this.contextAddAction.Text = "新規追加(&A)";
        this.contextAddAction.Click += new EventHandler(this.contextAddAction_Click);
        // 
        // contextEditAction
        // 
        this.contextEditAction.Name = "contextEditAction";
        this.contextEditAction.Size = new Size(180, 22);
        this.contextEditAction.Text = "編集(&E)";
        this.contextEditAction.Click += new EventHandler(this.contextEditAction_Click);
        // 
        // contextDeleteAction
        // 
        this.contextDeleteAction.Name = "contextDeleteAction";
        this.contextDeleteAction.Size = new Size(180, 22);
        this.contextDeleteAction.Text = "削除(&D)";
        this.contextDeleteAction.Click += new EventHandler(this.contextDeleteAction_Click);
        // 
        // contextDuplicateAction
        // 
        this.contextDuplicateAction.Name = "contextDuplicateAction";
        this.contextDuplicateAction.Size = new Size(180, 22);
        this.contextDuplicateAction.Text = "複製(&C)";
        this.contextDuplicateAction.Click += new EventHandler(this.contextDuplicateAction_Click);
        // 
        // contextMoveUp
        // 
        this.contextMoveUp.Name = "contextMoveUp";
        this.contextMoveUp.Size = new Size(180, 22);
        this.contextMoveUp.Text = "上へ移動(&U)";
        this.contextMoveUp.Click += new EventHandler(this.contextMoveUp_Click);
        // 
        // contextMoveDown
        // 
        this.contextMoveDown.Name = "contextMoveDown";
        this.contextMoveDown.Size = new Size(180, 22);
        this.contextMoveDown.Text = "下へ移動(&D)";
        this.contextMoveDown.Click += new EventHandler(this.contextMoveDown_Click);
        // 
        // colActionType
        // 
        this.colActionType.Text = "種類";
        this.colActionType.Width = 100;
        // 
        // colActionDetail
        // 
        this.colActionDetail.Text = "内容";
        this.colActionDetail.Width = 240;
        // 
        // btnAddAction
        // 
        this.btnAddAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnAddAction.Location = new Point(147, 150);
        this.btnAddAction.Name = "btnAddAction";
        this.btnAddAction.Size = new Size(75, 26);
        this.btnAddAction.TabIndex = 10;
        this.btnAddAction.Text = "追加";
        this.btnAddAction.UseVisualStyleBackColor = true;
        this.btnAddAction.Click += new EventHandler(this.btnAddAction_Click);
        // 
        // btnEditAction
        // 
        this.btnEditAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnEditAction.Location = new Point(228, 150);
        this.btnEditAction.Name = "btnEditAction";
        this.btnEditAction.Size = new Size(75, 26);
        this.btnEditAction.TabIndex = 11;
        this.btnEditAction.Text = "編集";
        this.btnEditAction.UseVisualStyleBackColor = true;
        this.btnEditAction.Click += new EventHandler(this.btnEditAction_Click);
        // 
        // btnRemoveAction
        // 
        this.btnRemoveAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnRemoveAction.Location = new Point(309, 150);
        this.btnRemoveAction.Name = "btnRemoveAction";
        this.btnRemoveAction.Size = new Size(75, 26);
        this.btnRemoveAction.TabIndex = 12;
        this.btnRemoveAction.Text = "削除";
        this.btnRemoveAction.UseVisualStyleBackColor = true;
        this.btnRemoveAction.Click += new EventHandler(this.btnRemoveAction_Click);
        // 
        // btnOk
        // 
        this.btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnOk.Location = new Point(228, 350);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new Size(75, 28);
        this.btnOk.TabIndex = 14;
        this.btnOk.Text = "OK";
        this.btnOk.UseVisualStyleBackColor = true;
        this.btnOk.Click += new EventHandler(this.btnOk_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnCancel.Location = new Point(309, 350);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(75, 28);
        this.btnCancel.TabIndex = 15;
        this.btnCancel.Text = "キャンセル";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
        // 
        // lblHotkey
        // 
        this.lblHotkey.AutoSize = true;
        // 「有効にする」チェックボックスと修飾キーの中間くらいに配置
        this.lblHotkey.Location = new Point(24, 45);
        this.lblHotkey.Name = "lblHotkey";
        this.lblHotkey.Size = new Size(57, 15);
        this.lblHotkey.TabIndex = 16;
        this.lblHotkey.Text = "ホットキー：";
        // 
        // lblLoop
        // 
        this.lblLoop.AutoSize = true;
        this.lblLoop.Location = new Point(24, 80);
        this.lblLoop.Name = "lblLoop";
        this.lblLoop.Size = new Size(61, 15);
        this.lblLoop.TabIndex = 17;
        this.lblLoop.Text = "ループ回数：";
        // 
        // lblLoopDelay
        // 
        this.lblLoopDelay.AutoSize = true;
        this.lblLoopDelay.Location = new Point(24, 110);
        this.lblLoopDelay.Name = "lblLoopDelay";
        this.lblLoopDelay.Size = new Size(104, 15);
        this.lblLoopDelay.TabIndex = 18;
        this.lblLoopDelay.Text = "ループ間遅延(ms)：";
        // 
        // lblActions
        // 
        this.lblActions.AutoSize = true;
        this.lblActions.Location = new Point(24, 155);
        this.lblActions.Name = "lblActions";
        this.lblActions.Size = new Size(58, 15);
        this.lblActions.TabIndex = 19;
        this.lblActions.Text = "アクション";
        // 
        // lblName
        // 
        this.lblName.AutoSize = true;
        this.lblName.Location = new Point(24, 14);
        this.lblName.Name = "lblName";
        this.lblName.Size = new Size(31, 15);
        this.lblName.TabIndex = 20;
        this.lblName.Text = "名前：";
        // 
        // HotkeyEditorForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(408, 400);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.lblActions);
        this.Controls.Add(this.lblLoopDelay);
        this.Controls.Add(this.lblLoop);
        this.Controls.Add(this.lblHotkey);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.btnRemoveAction);
        this.Controls.Add(this.btnEditAction);
        this.Controls.Add(this.btnAddAction);
        this.Controls.Add(this.actionDragIndicatorPanel);
        this.Controls.Add(this.listActions);
        this.Controls.Add(this.numLoopDelay);
        this.Controls.Add(this.numLoopCount);
        this.Controls.Add(this.chkConfirm);
        this.Controls.Add(this.cmbKey);
        this.Controls.Add(this.chkWin);
        this.Controls.Add(this.chkShift);
        this.Controls.Add(this.chkAlt);
        this.Controls.Add(this.chkCtrl);
        this.Controls.Add(this.txtName);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "HotkeyEditorForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "ホットキー編集";
        this.actionContextMenu.ResumeLayout(false);
        this.actionDragIndicatorPanel.ResumeLayout(false);
        ((ISupportInitialize)this.numLoopCount).EndInit();
        ((ISupportInitialize)this.numLoopDelay).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion
}

