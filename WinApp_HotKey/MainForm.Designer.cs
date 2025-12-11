using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinApp_HotKey;

partial class MainForm
{
    private IContainer components = null!;
    private ListView listHotkeys = null!;
    private ColumnHeader colName = null!;
    private ColumnHeader colHotkey = null!;
    private ColumnHeader colActions = null!;
    private ColumnHeader colEnabled = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnRemove = null!;
    private Button btnSave = null!;
    private Button btnReload = null!;
    private CheckBox chkHotkeysEnabled = null!;
    private Label lblStatus = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private ToolStripMenuItem trayToggleMenuItem = null!;
    private ToolStripMenuItem trayOpenMenuItem = null!;
    private ToolStripMenuItem trayExitMenuItem = null!;
    private Panel footerPanel = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;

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
        this.listHotkeys = new ListView();
        this.colName = new ColumnHeader();
        this.colHotkey = new ColumnHeader();
        this.colActions = new ColumnHeader();
        this.colEnabled = new ColumnHeader();
        this.btnAdd = new Button();
        this.btnEdit = new Button();
        this.btnRemove = new Button();
        this.btnSave = new Button();
        this.btnReload = new Button();
        this.chkHotkeysEnabled = new CheckBox();
        this.lblStatus = new Label();
        this.trayIcon = new NotifyIcon(this.components);
        this.trayMenu = new ContextMenuStrip(this.components);
        this.trayToggleMenuItem = new ToolStripMenuItem();
        this.trayOpenMenuItem = new ToolStripMenuItem();
        this.trayExitMenuItem = new ToolStripMenuItem();
        this.footerPanel = new Panel();
        this.headerPanel = new Panel();
        this.lblTitle = new Label();
        this.trayMenu.SuspendLayout();
        this.footerPanel.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // listHotkeys
        // 
        this.listHotkeys.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.listHotkeys.Columns.AddRange(new ColumnHeader[] { this.colName, this.colHotkey, this.colActions, this.colEnabled });
        this.listHotkeys.CheckBoxes = true;
        this.listHotkeys.FullRowSelect = true;
        this.listHotkeys.HideSelection = false;
        this.listHotkeys.Location = new Point(16, 72);
        this.listHotkeys.MultiSelect = false;
        this.listHotkeys.Name = "listHotkeys";
        this.listHotkeys.Size = new Size(720, 320);
        this.listHotkeys.TabIndex = 0;
        this.listHotkeys.UseCompatibleStateImageBehavior = false;
        this.listHotkeys.View = View.Details;
        this.listHotkeys.ItemChecked += new ItemCheckedEventHandler(this.listHotkeys_ItemChecked);
        // 
        // colName
        // 
        this.colName.Text = "名前";
        this.colName.Width = 160;
        // 
        // colHotkey
        // 
        this.colHotkey.Text = "ホットキー";
        this.colHotkey.Width = 150;
        // 
        // colActions
        // 
        this.colActions.Text = "アクション";
        this.colActions.Width = 300;
        // 
        // colEnabled
        // 
        this.colEnabled.Text = "状態";
        this.colEnabled.Width = 80;
        // 
        // btnAdd
        // 
        this.btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnAdd.Location = new Point(16, 404);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new Size(90, 28);
        this.btnAdd.TabIndex = 1;
        this.btnAdd.Text = "追加";
        this.btnAdd.UseVisualStyleBackColor = true;
        this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
        // 
        // btnEdit
        // 
        this.btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnEdit.Location = new Point(112, 404);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new Size(90, 28);
        this.btnEdit.TabIndex = 2;
        this.btnEdit.Text = "編集";
        this.btnEdit.UseVisualStyleBackColor = true;
        this.btnEdit.Click += new EventHandler(this.btnEdit_Click);
        // 
        // btnRemove
        // 
        this.btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this.btnRemove.Location = new Point(208, 404);
        this.btnRemove.Name = "btnRemove";
        this.btnRemove.Size = new Size(90, 28);
        this.btnRemove.TabIndex = 3;
        this.btnRemove.Text = "削除";
        this.btnRemove.UseVisualStyleBackColor = true;
        this.btnRemove.Click += new EventHandler(this.btnRemove_Click);
        // 
        // btnSave
        // 
        this.btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnSave.Location = new Point(542, 404);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(90, 28);
        this.btnSave.TabIndex = 4;
        this.btnSave.Text = "保存";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new EventHandler(this.btnSave_Click);
        // 
        // btnReload
        // 
        this.btnReload.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnReload.Location = new Point(638, 404);
        this.btnReload.Name = "btnReload";
        this.btnReload.Size = new Size(98, 28);
        this.btnReload.TabIndex = 5;
        this.btnReload.Text = "再読込";
        this.btnReload.UseVisualStyleBackColor = true;
        this.btnReload.Click += new EventHandler(this.btnReload_Click);
        // 
        // chkHotkeysEnabled
        // 
        this.chkHotkeysEnabled.AutoSize = true;
        this.chkHotkeysEnabled.Location = new Point(16, 16);
        this.chkHotkeysEnabled.Name = "chkHotkeysEnabled";
        this.chkHotkeysEnabled.Size = new Size(165, 19);
        this.chkHotkeysEnabled.TabIndex = 6;
        this.chkHotkeysEnabled.Text = "ホットキーを有効にする";
        this.chkHotkeysEnabled.UseVisualStyleBackColor = true;
        this.chkHotkeysEnabled.CheckedChanged += new EventHandler(this.chkHotkeysEnabled_CheckedChanged);
        // 
        // lblStatus
        // 
        this.lblStatus.Anchor = AnchorStyles.Left;
        this.lblStatus.AutoSize = true;
        this.lblStatus.ForeColor = Color.FromArgb(64, 64, 64);
        this.lblStatus.Location = new Point(12, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(38, 15);
        this.lblStatus.TabIndex = 7;
        this.lblStatus.Text = "Ready";
        // 
        // trayIcon
        // 
        this.trayIcon.ContextMenuStrip = this.trayMenu;
        this.trayIcon.Text = "HotKey";
        this.trayIcon.Visible = true;
        this.trayIcon.DoubleClick += new EventHandler(this.trayOpenMenuItem_Click);
        // 
        // trayMenu
        // 
        this.trayMenu.Items.AddRange(new ToolStripItem[] { this.trayToggleMenuItem, this.trayOpenMenuItem, this.trayExitMenuItem });
        this.trayMenu.Name = "trayMenu";
        this.trayMenu.Size = new Size(169, 70);
        // 
        // trayToggleMenuItem
        // 
        this.trayToggleMenuItem.CheckOnClick = true;
        this.trayToggleMenuItem.Name = "trayToggleMenuItem";
        this.trayToggleMenuItem.Size = new Size(168, 22);
        this.trayToggleMenuItem.Text = "ホットキーを無効化";
        this.trayToggleMenuItem.Click += new EventHandler(this.trayToggleMenuItem_Click);
        // 
        // trayOpenMenuItem
        // 
        this.trayOpenMenuItem.Name = "trayOpenMenuItem";
        this.trayOpenMenuItem.Size = new Size(168, 22);
        this.trayOpenMenuItem.Text = "設定を開く";
        this.trayOpenMenuItem.Click += new EventHandler(this.trayOpenMenuItem_Click);
        // 
        // trayExitMenuItem
        // 
        this.trayExitMenuItem.Name = "trayExitMenuItem";
        this.trayExitMenuItem.Size = new Size(168, 22);
        this.trayExitMenuItem.Text = "終了";
        this.trayExitMenuItem.Click += new EventHandler(this.trayExitMenuItem_Click);
        // 
        // footerPanel
        // 
        this.footerPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.footerPanel.BackColor = Color.FromArgb(245, 245, 245);
        this.footerPanel.Controls.Add(this.lblStatus);
        this.footerPanel.Location = new Point(0, 448);
        this.footerPanel.Name = "footerPanel";
        this.footerPanel.Size = new Size(752, 36);
        this.footerPanel.TabIndex = 8;
        // 
        // headerPanel
        // 
        this.headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.headerPanel.BackColor = Color.FromArgb(245, 245, 245);
        this.headerPanel.Controls.Add(this.lblTitle);
        this.headerPanel.Controls.Add(this.chkHotkeysEnabled);
        this.headerPanel.Location = new Point(0, 0);
        this.headerPanel.Name = "headerPanel";
        this.headerPanel.Size = new Size(752, 56);
        this.headerPanel.TabIndex = 9;
        // 
        // lblTitle
        // 
        this.lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        this.lblTitle.Location = new Point(580, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(140, 23);
        this.lblTitle.TabIndex = 7;
        this.lblTitle.Text = "HotKey Manager";
        this.lblTitle.TextAlign = ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.ClientSize = new Size(752, 484);
        this.Controls.Add(this.headerPanel);
        this.Controls.Add(this.footerPanel);
        this.Controls.Add(this.btnReload);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnRemove);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.listHotkeys);
        this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.MinimumSize = new Size(660, 360);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "HotKey";
        this.Resize += new EventHandler(this.MainForm_Resize);
        this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
        this.trayMenu.ResumeLayout(false);
        this.footerPanel.ResumeLayout(false);
        this.footerPanel.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.ResumeLayout(false);

    }

    #endregion
}
