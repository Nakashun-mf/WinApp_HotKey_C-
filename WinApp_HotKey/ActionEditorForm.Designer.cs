using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinApp_HotKey;

partial class ActionEditorForm
{
    private IContainer components = null!;
    private ComboBox cmbType = null!;
    private Panel pnlSendKeys = null!;
    private Panel pnlText = null!;
    private Panel pnlSequential = null!;
    private Panel pnlDelay = null!;
    private TextBox txtSendKeys = null!;
    private TextBox txtText = null!;
    private NumericUpDown numDelay = null!;
    private NumericUpDown numSeqStart = null!;
    private NumericUpDown numSeqCurrent = null!;
    private NumericUpDown numSeqStep = null!;
    private NumericUpDown numSeqPad = null!;
    private TextBox txtSeqPrefix = null!;
    private TextBox txtSeqSuffix = null!;
    private Button btnOk = null!;
    private Button btnCancel = null!;
    private Label lblType = null!;
    private Label lblSeqStart = null!;
    private Label lblSeqCurrent = null!;
    private Label lblSeqStep = null!;
    private Label lblSeqPad = null!;
    private Label lblSeqPrefix = null!;
    private Label lblSeqSuffix = null!;
    private Label lblSendKeysHint = null!;
    private Label lblTextHint = null!;
    private Label lblDelay = null!;
    private Button btnStartRecord = null!;
    private Button btnStopRecord = null!;
    private TextBox txtRecordedDisplay = null!;

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new Container();
        this.cmbType = new ComboBox();
        this.pnlSendKeys = new Panel();
        this.lblSendKeysHint = new Label();
        this.txtSendKeys = new TextBox();
        this.btnStartRecord = new Button();
        this.btnStopRecord = new Button();
        this.txtRecordedDisplay = new TextBox();
        this.pnlText = new Panel();
        this.lblTextHint = new Label();
        this.txtText = new TextBox();
        this.pnlSequential = new Panel();
        this.lblSeqSuffix = new Label();
        this.txtSeqSuffix = new TextBox();
        this.lblSeqPrefix = new Label();
        this.txtSeqPrefix = new TextBox();
        this.lblSeqPad = new Label();
        this.numSeqPad = new NumericUpDown();
        this.lblSeqStep = new Label();
        this.numSeqStep = new NumericUpDown();
        this.lblSeqCurrent = new Label();
        this.numSeqCurrent = new NumericUpDown();
        this.lblSeqStart = new Label();
        this.numSeqStart = new NumericUpDown();
        this.pnlDelay = new Panel();
        this.lblDelay = new Label();
        this.numDelay = new NumericUpDown();
        this.btnOk = new Button();
        this.btnCancel = new Button();
        this.lblType = new Label();
        this.pnlSendKeys.SuspendLayout();
        this.pnlText.SuspendLayout();
        this.pnlSequential.SuspendLayout();
        ((ISupportInitialize)this.numSeqPad).BeginInit();
        ((ISupportInitialize)this.numSeqStep).BeginInit();
        ((ISupportInitialize)this.numSeqCurrent).BeginInit();
        ((ISupportInitialize)this.numSeqStart).BeginInit();
        this.pnlDelay.SuspendLayout();
        ((ISupportInitialize)this.numDelay).BeginInit();
        this.SuspendLayout();
        // 
        // cmbType
        // 
        this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbType.FormattingEnabled = true;
        this.cmbType.Location = new Point(24, 32);
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new Size(240, 23);
        this.cmbType.TabIndex = 0;
        this.cmbType.SelectedIndexChanged += new EventHandler(this.cmbType_SelectedIndexChanged);
        // 
        // pnlSendKeys
        // 
        this.pnlSendKeys.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlSendKeys.Controls.Add(this.txtRecordedDisplay);
        this.pnlSendKeys.Controls.Add(this.btnStopRecord);
        this.pnlSendKeys.Controls.Add(this.btnStartRecord);
        this.pnlSendKeys.Controls.Add(this.lblSendKeysHint);
        this.pnlSendKeys.Controls.Add(this.txtSendKeys);
        this.pnlSendKeys.Location = new Point(24, 74);
        this.pnlSendKeys.Name = "pnlSendKeys";
        this.pnlSendKeys.Size = new Size(360, 120);
        this.pnlSendKeys.TabIndex = 1;
        // 
        // lblSendKeysHint
        // 
        this.lblSendKeysHint.AutoSize = true;
        this.lblSendKeysHint.ForeColor = Color.DimGray;
        this.lblSendKeysHint.Location = new Point(3, 94);
        this.lblSendKeysHint.Name = "lblSendKeysHint";
        this.lblSendKeysHint.Size = new Size(320, 15);
        this.lblSendKeysHint.TabIndex = 1;
        this.lblSendKeysHint.Text = "例: ^v (Ctrl+V) / ^{DOWN} (Ctrl+矢印下)   記録中は全キー入力がこの画面に送られます。";
        // 
        // txtSendKeys
        // 
        this.txtSendKeys.Location = new Point(3, 12);
        this.txtSendKeys.Name = "txtSendKeys";
        this.txtSendKeys.PlaceholderText = "SendKeys 形式で入力";
        this.txtSendKeys.Size = new Size(340, 23);
        this.txtSendKeys.TabIndex = 0;
        // 
        // btnStartRecord
        // 
        this.btnStartRecord.Location = new Point(3, 50);
        this.btnStartRecord.Name = "btnStartRecord";
        this.btnStartRecord.Size = new Size(90, 27);
        this.btnStartRecord.TabIndex = 2;
        this.btnStartRecord.Text = "記録開始";
        this.btnStartRecord.UseVisualStyleBackColor = true;
        this.btnStartRecord.Click += new EventHandler(this.btnStartRecord_Click);
        // 
        // btnStopRecord
        // 
        this.btnStopRecord.Location = new Point(99, 50);
        this.btnStopRecord.Name = "btnStopRecord";
        this.btnStopRecord.Size = new Size(90, 27);
        this.btnStopRecord.TabIndex = 3;
        this.btnStopRecord.Text = "記録停止";
        this.btnStopRecord.UseVisualStyleBackColor = true;
        this.btnStopRecord.Click += new EventHandler(this.btnStopRecord_Click);
        // 
        // txtRecordedDisplay
        // 
        this.txtRecordedDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtRecordedDisplay.Location = new Point(195, 52);
        this.txtRecordedDisplay.Name = "txtRecordedDisplay";
        this.txtRecordedDisplay.ReadOnly = true;
        this.txtRecordedDisplay.PlaceholderText = "記録したキー列 (例: Ctrl+Shift+S, Enter)";
        this.txtRecordedDisplay.Size = new Size(148, 23);
        this.txtRecordedDisplay.TabIndex = 4;
        // 
        // pnlText
        // 
        this.pnlText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlText.Controls.Add(this.lblTextHint);
        this.pnlText.Controls.Add(this.txtText);
        this.pnlText.Location = new Point(24, 74);
        this.pnlText.Name = "pnlText";
        this.pnlText.Size = new Size(360, 80);
        this.pnlText.TabIndex = 2;
        // 
        // lblTextHint
        // 
        this.lblTextHint.AutoSize = true;
        this.lblTextHint.ForeColor = Color.DimGray;
        this.lblTextHint.Location = new Point(3, 46);
        this.lblTextHint.Name = "lblTextHint";
        this.lblTextHint.Size = new Size(166, 15);
        this.lblTextHint.TabIndex = 1;
        this.lblTextHint.Text = "そのまま入力されます。";
        // 
        // txtText
        // 
        this.txtText.Location = new Point(3, 12);
        this.txtText.Name = "txtText";
        this.txtText.PlaceholderText = "定型テキスト";
        this.txtText.Size = new Size(340, 23);
        this.txtText.TabIndex = 0;
        // 
        // pnlSequential
        // 
        this.pnlSequential.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlSequential.Controls.Add(this.lblSeqSuffix);
        this.pnlSequential.Controls.Add(this.txtSeqSuffix);
        this.pnlSequential.Controls.Add(this.lblSeqPrefix);
        this.pnlSequential.Controls.Add(this.txtSeqPrefix);
        this.pnlSequential.Controls.Add(this.lblSeqPad);
        this.pnlSequential.Controls.Add(this.numSeqPad);
        this.pnlSequential.Controls.Add(this.lblSeqStep);
        this.pnlSequential.Controls.Add(this.numSeqStep);
        this.pnlSequential.Controls.Add(this.lblSeqCurrent);
        this.pnlSequential.Controls.Add(this.numSeqCurrent);
        this.pnlSequential.Controls.Add(this.lblSeqStart);
        this.pnlSequential.Controls.Add(this.numSeqStart);
        this.pnlSequential.Location = new Point(24, 74);
        this.pnlSequential.Name = "pnlSequential";
        this.pnlSequential.Size = new Size(360, 150);
        this.pnlSequential.TabIndex = 3;
        // 
        // lblSeqSuffix
        // 
        this.lblSeqSuffix.AutoSize = true;
        this.lblSeqSuffix.Location = new Point(184, 108);
        this.lblSeqSuffix.Name = "lblSeqSuffix";
        this.lblSeqSuffix.Size = new Size(31, 15);
        this.lblSeqSuffix.TabIndex = 11;
        this.lblSeqSuffix.Text = "接尾";
        // 
        // txtSeqSuffix
        // 
        this.txtSeqSuffix.Location = new Point(221, 105);
        this.txtSeqSuffix.Name = "txtSeqSuffix";
        this.txtSeqSuffix.PlaceholderText = "例) )";
        this.txtSeqSuffix.Size = new Size(120, 23);
        this.txtSeqSuffix.TabIndex = 10;
        // 
        // lblSeqPrefix
        // 
        this.lblSeqPrefix.AutoSize = true;
        this.lblSeqPrefix.Location = new Point(14, 108);
        this.lblSeqPrefix.Name = "lblSeqPrefix";
        this.lblSeqPrefix.Size = new Size(31, 15);
        this.lblSeqPrefix.TabIndex = 9;
        this.lblSeqPrefix.Text = "接頭";
        // 
        // txtSeqPrefix
        // 
        this.txtSeqPrefix.Location = new Point(51, 105);
        this.txtSeqPrefix.Name = "txtSeqPrefix";
        this.txtSeqPrefix.PlaceholderText = "例) No.";
        this.txtSeqPrefix.Size = new Size(120, 23);
        this.txtSeqPrefix.TabIndex = 8;
        // 
        // lblSeqPad
        // 
        this.lblSeqPad.AutoSize = true;
        this.lblSeqPad.Location = new Point(184, 64);
        this.lblSeqPad.Name = "lblSeqPad";
        this.lblSeqPad.Size = new Size(65, 15);
        this.lblSeqPad.TabIndex = 7;
        this.lblSeqPad.Text = "ゼロ埋め桁";
        // 
        // numSeqPad
        // 
        this.numSeqPad.Location = new Point(255, 62);
        this.numSeqPad.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
        this.numSeqPad.Name = "numSeqPad";
        this.numSeqPad.Size = new Size(86, 23);
        this.numSeqPad.TabIndex = 6;
        // 
        // lblSeqStep
        // 
        this.lblSeqStep.AutoSize = true;
        this.lblSeqStep.Location = new Point(14, 64);
        this.lblSeqStep.Name = "lblSeqStep";
        this.lblSeqStep.Size = new Size(31, 15);
        this.lblSeqStep.TabIndex = 5;
        this.lblSeqStep.Text = "増分";
        // 
        // numSeqStep
        // 
        this.numSeqStep.Location = new Point(51, 62);
        this.numSeqStep.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        this.numSeqStep.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numSeqStep.Name = "numSeqStep";
        this.numSeqStep.Size = new Size(100, 23);
        this.numSeqStep.TabIndex = 4;
        this.numSeqStep.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblSeqCurrent
        // 
        this.lblSeqCurrent.AutoSize = true;
        this.lblSeqCurrent.Location = new Point(184, 24);
        this.lblSeqCurrent.Name = "lblSeqCurrent";
        this.lblSeqCurrent.Size = new Size(55, 15);
        this.lblSeqCurrent.TabIndex = 3;
        this.lblSeqCurrent.Text = "現在値";
        // 
        // numSeqCurrent
        // 
        this.numSeqCurrent.Location = new Point(255, 22);
        this.numSeqCurrent.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numSeqCurrent.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        this.numSeqCurrent.Name = "numSeqCurrent";
        this.numSeqCurrent.Size = new Size(86, 23);
        this.numSeqCurrent.TabIndex = 2;
        this.numSeqCurrent.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblSeqStart
        // 
        this.lblSeqStart.AutoSize = true;
        this.lblSeqStart.Location = new Point(14, 24);
        this.lblSeqStart.Name = "lblSeqStart";
        this.lblSeqStart.Size = new Size(31, 15);
        this.lblSeqStart.TabIndex = 1;
        this.lblSeqStart.Text = "開始";
        // 
        // numSeqStart
        // 
        this.numSeqStart.Location = new Point(51, 22);
        this.numSeqStart.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numSeqStart.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        this.numSeqStart.Name = "numSeqStart";
        this.numSeqStart.Size = new Size(100, 23);
        this.numSeqStart.TabIndex = 0;
        this.numSeqStart.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // pnlDelay
        // 
        this.pnlDelay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlDelay.Controls.Add(this.lblDelay);
        this.pnlDelay.Controls.Add(this.numDelay);
        this.pnlDelay.Location = new Point(24, 74);
        this.pnlDelay.Name = "pnlDelay";
        this.pnlDelay.Size = new Size(360, 60);
        this.pnlDelay.TabIndex = 4;
        // 
        // lblDelay
        // 
        this.lblDelay.AutoSize = true;
        this.lblDelay.Location = new Point(3, 16);
        this.lblDelay.Name = "lblDelay";
        this.lblDelay.Size = new Size(70, 15);
        this.lblDelay.TabIndex = 1;
        this.lblDelay.Text = "遅延 (ms)";
        // 
        // numDelay
        // 
        this.numDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        this.numDelay.Location = new Point(79, 14);
        this.numDelay.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        this.numDelay.Name = "numDelay";
        this.numDelay.Size = new Size(120, 23);
        this.numDelay.TabIndex = 0;
        // 
        // btnOk
        // 
        this.btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnOk.Location = new Point(210, 266);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new Size(75, 28);
        this.btnOk.TabIndex = 5;
        this.btnOk.Text = "OK";
        this.btnOk.UseVisualStyleBackColor = true;
        this.btnOk.Click += new EventHandler(this.btnOk_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this.btnCancel.Location = new Point(291, 266);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(75, 28);
        this.btnCancel.TabIndex = 6;
        this.btnCancel.Text = "キャンセル";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
        // 
        // lblType
        // 
        this.lblType.AutoSize = true;
        this.lblType.Location = new Point(24, 14);
        this.lblType.Name = "lblType";
        this.lblType.Size = new Size(31, 15);
        this.lblType.TabIndex = 7;
        this.lblType.Text = "種類";
        // 
        // ActionEditorForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(384, 312);
        this.Controls.Add(this.lblType);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.pnlDelay);
        this.Controls.Add(this.pnlSequential);
        this.Controls.Add(this.pnlText);
        this.Controls.Add(this.pnlSendKeys);
        this.Controls.Add(this.cmbType);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ActionEditorForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "アクション編集";
        this.pnlSendKeys.ResumeLayout(false);
        this.pnlSendKeys.PerformLayout();
        this.pnlText.ResumeLayout(false);
        this.pnlText.PerformLayout();
        this.pnlSequential.ResumeLayout(false);
        this.pnlSequential.PerformLayout();
        ((ISupportInitialize)this.numSeqPad).EndInit();
        ((ISupportInitialize)this.numSeqStep).EndInit();
        ((ISupportInitialize)this.numSeqCurrent).EndInit();
        ((ISupportInitialize)this.numSeqStart).EndInit();
        this.pnlDelay.ResumeLayout(false);
        this.pnlDelay.PerformLayout();
        ((ISupportInitialize)this.numDelay).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion
}

