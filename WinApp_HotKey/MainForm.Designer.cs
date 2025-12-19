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
    private Button btnStart = null!;
    private Button btnStop = null!;
    private Label lblStatus = null!;
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private ToolStripMenuItem trayToggleMenuItem = null!;
    private ToolStripMenuItem trayOpenMenuItem = null!;
    private ToolStripMenuItem trayExitMenuItem = null!;
    private Panel footerPanel = null!;
    private Panel headerPanel = null!;
    private ContextMenuStrip listContextMenu = null!;
    private ToolStripMenuItem contextAdd = null!;
    private ToolStripMenuItem contextEdit = null!;
    private ToolStripMenuItem contextDelete = null!;
    private ToolStripMenuItem contextToggleEnable = null!;
    private ToolStripMenuItem contextDuplicate = null!;
    private Panel dragIndicatorPanel = null!;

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
        this.btnStart = new Button();
        this.btnStop = new Button();
        this.menuStrip1 = new MenuStrip();
        this.menuFile = new ToolStripMenuItem();
        this.menuSettings = new ToolStripMenuItem();
        this.menuHelp = new ToolStripMenuItem();
        this.menuImport = new ToolStripMenuItem();
        this.menuExport = new ToolStripMenuItem();
        this.menuExit = new ToolStripMenuItem();
        this.menuHelpUsage = new ToolStripMenuItem();
        this.menuHelpAbout = new ToolStripMenuItem();
        this.lblStatus = new Label();
        this.trayIcon = new NotifyIcon(this.components);
        this.trayMenu = new ContextMenuStrip(this.components);
        this.trayToggleMenuItem = new ToolStripMenuItem();
        this.trayOpenMenuItem = new ToolStripMenuItem();
        this.trayExitMenuItem = new ToolStripMenuItem();
        this.footerPanel = new Panel();
        this.headerPanel = new Panel();
        this.listContextMenu = new ContextMenuStrip(this.components);
        this.contextAdd = new ToolStripMenuItem();
        this.contextEdit = new ToolStripMenuItem();
        this.contextDelete = new ToolStripMenuItem();
        this.contextToggleEnable = new ToolStripMenuItem();
        this.contextDuplicate = new ToolStripMenuItem();
        this.dragIndicatorPanel = new TransparentPanel();
        this.trayMenu.SuspendLayout();
        this.listContextMenu.SuspendLayout();
        this.footerPanel.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.dragIndicatorPanel.SuspendLayout();
        this.menuStrip1.SuspendLayout();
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
        this.listHotkeys.MultiSelect = true;
        this.listHotkeys.Name = "listHotkeys";
        this.listHotkeys.Size = new Size(720, 320);
        this.listHotkeys.TabIndex = 0;
        this.listHotkeys.UseCompatibleStateImageBehavior = false;
        this.listHotkeys.View = View.Details;
        this.listHotkeys.AllowDrop = true;
        this.listHotkeys.ContextMenuStrip = this.listContextMenu;
        this.listHotkeys.ItemChecked += new ItemCheckedEventHandler(this.listHotkeys_ItemChecked);
        this.listHotkeys.DoubleClick += new EventHandler(this.listHotkeys_DoubleClick);
        this.listHotkeys.MouseDown += new MouseEventHandler(this.listHotkeys_MouseDown);
        this.listHotkeys.ItemDrag += new ItemDragEventHandler(this.listHotkeys_ItemDrag);
        this.listHotkeys.DragEnter += new DragEventHandler(this.listHotkeys_DragEnter);
        this.listHotkeys.DragOver += new DragEventHandler(this.listHotkeys_DragOver);
        this.listHotkeys.DragDrop += new DragEventHandler(this.listHotkeys_DragDrop);
        this.listHotkeys.DragLeave += new EventHandler(this.listHotkeys_DragLeave);
        this.listHotkeys.SelectedIndexChanged += new EventHandler(this.listHotkeys_SelectedIndexChanged);
        // 
        // dragIndicatorPanel
        // 
        this.dragIndicatorPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dragIndicatorPanel.BackColor = Color.Transparent;
        this.dragIndicatorPanel.Location = new Point(16, 72);
        this.dragIndicatorPanel.Name = "dragIndicatorPanel";
        this.dragIndicatorPanel.Size = new Size(720, 320);
        this.dragIndicatorPanel.TabIndex = 11;
        this.dragIndicatorPanel.Visible = false;
        this.dragIndicatorPanel.Paint += new PaintEventHandler(this.dragIndicatorPanel_Paint);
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
        this.headerPanel.Location = new Point(0, 24);
        this.headerPanel.Name = "headerPanel";
        this.headerPanel.Size = new Size(752, 40);
        this.headerPanel.TabIndex = 9;
        // 
        // btnStart
        // 
        this.btnStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnStart.AutoSize = true;
        this.btnStart.Location = new Point(542, 404);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new Size(90, 27);
        this.btnStart.TabIndex = 4;
        this.btnStart.Text = "開始";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new EventHandler(this.btnStart_Click);
        // 
        // btnStop
        // 
        this.btnStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnStop.AutoSize = true;
        this.btnStop.Location = new Point(638, 404);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new Size(90, 27);
        this.btnStop.TabIndex = 5;
        this.btnStop.Text = "終了";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new EventHandler(this.btnStop_Click);
        // 
        // listContextMenu
        // 
        this.listContextMenu.Items.AddRange(new ToolStripItem[] {
            this.contextAdd,
            this.contextEdit,
            this.contextDelete,
            this.contextToggleEnable,
            this.contextDuplicate});
        this.listContextMenu.Name = "listContextMenu";
        this.listContextMenu.Size = new Size(181, 114);
        this.listContextMenu.Opening += new CancelEventHandler(this.listContextMenu_Opening);
        // 
        // contextAdd
        // 
        this.contextAdd.Name = "contextAdd";
        this.contextAdd.Size = new Size(180, 22);
        this.contextAdd.Text = "新規追加(&A)";
        this.contextAdd.Click += new EventHandler(this.contextAdd_Click);
        // 
        // contextEdit
        // 
        this.contextEdit.Name = "contextEdit";
        this.contextEdit.Size = new Size(180, 22);
        this.contextEdit.Text = "編集(&E)";
        this.contextEdit.Click += new EventHandler(this.contextEdit_Click);
        // 
        // contextDelete
        // 
        this.contextDelete.Name = "contextDelete";
        this.contextDelete.Size = new Size(180, 22);
        this.contextDelete.Text = "削除(&D)";
        this.contextDelete.Click += new EventHandler(this.contextDelete_Click);
        // 
        // contextToggleEnable
        // 
        this.contextToggleEnable.Name = "contextToggleEnable";
        this.contextToggleEnable.Size = new Size(180, 22);
        this.contextToggleEnable.Text = "有効/無効切り替え(&T)";
        this.contextToggleEnable.Click += new EventHandler(this.contextToggleEnable_Click);
        // 
        // contextDuplicate
        // 
        this.contextDuplicate.Name = "contextDuplicate";
        this.contextDuplicate.Size = new Size(180, 22);
        this.contextDuplicate.Text = "複製(&C)";
        this.contextDuplicate.Click += new EventHandler(this.contextDuplicate_Click);
        // 
        // menuStrip1
        // 
        this.menuStrip1.Items.AddRange(new ToolStripItem[] { this.menuFile, this.menuSettings, this.menuHelp });
        this.menuStrip1.Location = new Point(0, 0);
        this.menuStrip1.Name = "menuStrip1";
        this.menuStrip1.Size = new Size(752, 24);
        this.menuStrip1.TabIndex = 10;
        this.menuStrip1.Text = "menuStrip1";
        // 
        // menuFile
        // 
        this.menuFile.DropDownItems.AddRange(new ToolStripItem[] {
            this.menuImport,
            this.menuExport,
            new ToolStripSeparator(),
            this.menuExit});
        this.menuFile.Name = "menuFile";
        this.menuFile.Size = new Size(66, 20);
        this.menuFile.Text = "ファイル(&F)";
        // 
        // menuSettings
        // 
        this.menuSettings.Name = "menuSettings";
        this.menuSettings.Size = new Size(59, 20);
        this.menuSettings.Text = "設定(&S)";
        // 
        // menuHelp
        // 
        this.menuHelp.DropDownItems.AddRange(new ToolStripItem[] {
            this.menuHelpUsage,
            this.menuHelpAbout});
        this.menuHelp.Name = "menuHelp";
        this.menuHelp.Size = new Size(63, 20);
        this.menuHelp.Text = "ヘルプ(&H)";
        // 
        // menuImport
        // 
        this.menuImport.Name = "menuImport";
        this.menuImport.Size = new Size(158, 22);
        this.menuImport.Text = "インポート(&I)...";
        this.menuImport.Click += new EventHandler(this.menuImport_Click);
        // 
        // menuExport
        // 
        this.menuExport.Name = "menuExport";
        this.menuExport.Size = new Size(158, 22);
        this.menuExport.Text = "エクスポート(&E)...";
        this.menuExport.Click += new EventHandler(this.menuExport_Click);
        // 
        // menuExit
        // 
        this.menuExit.Name = "menuExit";
        this.menuExit.Size = new Size(158, 22);
        this.menuExit.Text = "終了(&X)";
        this.menuExit.Click += new EventHandler(this.menuExit_Click);
        // 
        // menuHelpUsage
        // 
        this.menuHelpUsage.Name = "menuHelpUsage";
        this.menuHelpUsage.Size = new Size(180, 22);
        this.menuHelpUsage.Text = "使い方(&U)";
        this.menuHelpUsage.Click += new EventHandler(this.menuHelpUsage_Click);
        // 
        // menuHelpAbout
        // 
        this.menuHelpAbout.Name = "menuHelpAbout";
        this.menuHelpAbout.Size = new Size(180, 22);
        this.menuHelpAbout.Text = "バージョン情報(&A)";
        this.menuHelpAbout.Click += new EventHandler(this.menuHelpAbout_Click);
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.ClientSize = new Size(752, 484);
        this.Controls.Add(this.menuStrip1);
        this.Controls.Add(this.headerPanel);
        this.Controls.Add(this.footerPanel);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.btnRemove);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.listHotkeys);
        this.Controls.Add(this.dragIndicatorPanel);
        this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        this.MinimumSize = new Size(660, 360);
        this.MainMenuStrip = this.menuStrip1;
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "HotKey";
        this.Resize += new EventHandler(this.MainForm_Resize);
        this.FormClosing += new FormClosingEventHandler(this.MainForm_FormClosing);
        this.trayMenu.ResumeLayout(false);
        this.listContextMenu.ResumeLayout(false);
        this.footerPanel.ResumeLayout(false);
        this.footerPanel.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.dragIndicatorPanel.ResumeLayout(false);
        this.menuStrip1.ResumeLayout(false);
        this.menuStrip1.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private MenuStrip menuStrip1 = null!;
    private ToolStripMenuItem menuFile = null!;
    private ToolStripMenuItem menuSettings = null!;
    private ToolStripMenuItem menuHelp = null!;
    private ToolStripMenuItem menuImport = null!;
    private ToolStripMenuItem menuExport = null!;
    private ToolStripMenuItem menuExit = null!;
    private ToolStripMenuItem menuHelpUsage = null!;
    private ToolStripMenuItem menuHelpAbout = null!;
}
