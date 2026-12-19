namespace NetworkMonitor;

partial class LoginDialog
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        _nameLabel = new Label();
        _txtName = new TextBox();
        _serverLabel = new Label();
        _txtServer = new TextBox();
        _openInvite = new Button();
        _portLabel = new Label();
        _port = new NumericUpDown();
        _authentication = new GroupBox();
        _myPinLabel = new Label();
        _myPin = new TextBox();
        _copy = new Button();
        _pinLabel = new Label();
        _serverPin = new TextBox();
        _guide = new Label();
        _consent = new Label();
        _notice = new Label();
        _login = new Button();
        _exit = new Button();
        ((System.ComponentModel.ISupportInitialize)_port).BeginInit();
        _authentication.SuspendLayout();
        _pairAgain = new Button();
        _advanced = new CheckBox();
        _manual = new CheckBox();
        SuspendLayout();
        //
        // _nameLabel
        //
        _nameLabel.Location = new Point(14, 14);
        _nameLabel.Name = "_nameLabel";
        _nameLabel.Size = new Size(96, 23);
        _nameLabel.TabIndex = 0;
        _nameLabel.AutoEllipsis = true;
        _nameLabel.Text = "Tên máy";
        _nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        _nameLabel.UseMnemonic = false;
        //
        // _txtName
        //
        _txtName.Location = new Point(120, 14);
        _txtName.Name = "_txtName";
        _txtName.Size = new Size(602, 23);
        _txtName.TabIndex = 1;
        _txtName.MaxLength = 48;
        _txtName.ReadOnly = true;
        _txtName.TabStop = false;
        //
        // _serverLabel
        //
        _serverLabel.Location = new Point(14, 48);
        _serverLabel.Name = "_serverLabel";
        _serverLabel.Size = new Size(96, 23);
        _serverLabel.TabIndex = 2;
        _serverLabel.AutoEllipsis = true;
        _serverLabel.Text = "IP máy chủ";
        _serverLabel.TextAlign = ContentAlignment.MiddleLeft;
        _serverLabel.UseMnemonic = false;
        //
        // _txtServer
        //
        _txtServer.Location = new Point(120, 48);
        _txtServer.Name = "_txtServer";
        _txtServer.Size = new Size(414, 23);
        _txtServer.TabIndex = 3;
        _txtServer.PlaceholderText = "IP Server trên LAN / Radmin hoặc 127.0.0.1 nếu cùng máy";
        //
        // _openInvite
        //
        _openInvite.Location = new Point(12, 47);
        _openInvite.Name = "_openInvite";
        _openInvite.Size = new Size(148, 28);
        _openInvite.TabIndex = 4;
        _openInvite.Text = "Mở lời mời…";
        _openInvite.UseVisualStyleBackColor = true;
        //
        // _portLabel
        //
        _portLabel.Location = new Point(371, 50);
        _portLabel.Name = "_portLabel";
        _portLabel.Size = new Size(53, 23);
        _portLabel.TabIndex = 4;
        _portLabel.AutoEllipsis = true;
        _portLabel.Text = "Cổng";
        _portLabel.TextAlign = ContentAlignment.MiddleLeft;
        _portLabel.UseMnemonic = false;
        //
        // _port
        //
        _port.Location = new Point(427, 50);
        _port.Name = "_port";
        _port.Size = new Size(104, 23);
        _port.TabIndex = 5;
        _port.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        _port.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
        _port.Value = new decimal(new int[] { 45888, 0, 0, 0 });
        //
        // _pairAgain
        //
        _pairAgain.Location = new Point(585, 47);
        _pairAgain.Name = "_pairAgain";
        _pairAgain.Size = new Size(112, 28);
        _pairAgain.TabIndex = 7;
        _pairAgain.Text = "Ghép lại";
        _pairAgain.UseVisualStyleBackColor = true;
        //
        // _advanced
        //
        _advanced.Location = new Point(548, 47);
        _advanced.Name = "_advanced";
        _advanced.Size = new Size(174, 25);
        _advanced.TabIndex = 4;
        _advanced.Text = "Nâng cao";
        //
        // _manual
        //
        _manual.Location = new Point(176, 49);
        _manual.Name = "_manual";
        _manual.Size = new Size(186, 25);
        _manual.TabIndex = 1;
        _manual.Text = "So mã hai máy";
        //
        // _authentication
        //
        _authentication.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _authentication.Location = new Point(12, 85);
        _authentication.Name = "_authentication";
        _authentication.Size = new Size(712, 163);
        _authentication.TabIndex = 6;
        _authentication.TabStop = false;
        _authentication.Text = "Cổng và ghép nối thủ công";
        _authentication.Controls.Add(_openInvite);
        _authentication.Controls.Add(_manual);
        _authentication.Controls.Add(_portLabel);
        _authentication.Controls.Add(_port);
        _authentication.Controls.Add(_pairAgain);
        _authentication.Controls.Add(_myPinLabel);
        _authentication.Controls.Add(_myPin);
        _authentication.Controls.Add(_copy);
        _authentication.Controls.Add(_pinLabel);
        _authentication.Controls.Add(_serverPin);
        _authentication.Controls.Add(_guide);
        //
        // _myPinLabel
        //
        _myPinLabel.Location = new Point(12, 89);
        _myPinLabel.Name = "_myPinLabel";
        _myPinLabel.Size = new Size(86, 23);
        _myPinLabel.TabIndex = 0;
        _myPinLabel.AutoEllipsis = true;
        _myPinLabel.Text = "Mã Client";
        _myPinLabel.TextAlign = ContentAlignment.MiddleLeft;
        _myPinLabel.UseMnemonic = false;
        //
        // _myPin
        //
        _myPin.Location = new Point(108, 89);
        _myPin.Name = "_myPin";
        _myPin.Size = new Size(495, 23);
        _myPin.TabIndex = 1;
        _myPin.ReadOnly = true;
        //
        // _copy
        //
        _copy.Location = new Point(612, 86);
        _copy.Name = "_copy";
        _copy.Size = new Size(88, 28);
        _copy.TabIndex = 2;
        _copy.Text = "Sao chép";
        _copy.UseVisualStyleBackColor = true;
        //
        // _pinLabel
        //
        _pinLabel.Location = new Point(12, 124);
        _pinLabel.Name = "_pinLabel";
        _pinLabel.Size = new Size(92, 23);
        _pinLabel.TabIndex = 3;
        _pinLabel.AutoEllipsis = true;
        _pinLabel.Text = "Mã máy chủ";
        _pinLabel.TextAlign = ContentAlignment.MiddleLeft;
        _pinLabel.UseMnemonic = false;
        //
        // _serverPin
        //
        _serverPin.Location = new Point(108, 124);
        _serverPin.Name = "_serverPin";
        _serverPin.PlaceholderText = "Tự lưu khi ghép thành công hoặc nhập SHA-256 nếu phê duyệt thủ công";
        _serverPin.MaxLength = 64;
        _serverPin.Size = new Size(592, 23);
        _serverPin.TabIndex = 4;
        //
        // _guide
        //
        _guide.Location = new Point(12, 18);
        _guide.Name = "_guide";
        _guide.Size = new Size(688, 28);
        _guide.TabIndex = 5;
        _guide.AutoEllipsis = true;
        _guide.Text = "Mặc định kết nối tự động. Chọn So mã hai máy nếu Server yêu cầu ghép thủ công.";
        _guide.TextAlign = ContentAlignment.MiddleLeft;
        _guide.UseMnemonic = false;
        //
        // _consent
        //
        _consent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _consent.Location = new Point(14, 255);
        _consent.Name = "_consent";
        _consent.Size = new Size(708, 36);
        _consent.TabIndex = 7;
        _consent.AutoEllipsis = true;
        _consent.Text = "Khi kết nối, bạn chia sẻ tên máy, tài khoản Windows, card mạng, lưu lượng, ping, tiến trình và kết nối với Server.";
        _consent.TextAlign = ContentAlignment.MiddleLeft;
        _consent.UseMnemonic = false;
        //
        // _notice
        //
        _notice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _notice.Location = new Point(14, 299);
        _notice.Name = "_notice";
        _notice.Size = new Size(488, 37);
        _notice.TabIndex = 8;
        _notice.AutoEllipsis = true;
        _notice.Text = "";
        _notice.TextAlign = ContentAlignment.MiddleLeft;
        _notice.UseMnemonic = false;
        //
        // _login
        //
        _login.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _login.Location = new Point(518, 304);
        _login.Name = "_login";
        _login.Size = new Size(98, 28);
        _login.TabIndex = 9;
        _login.Text = "Kết nối";
        _login.UseVisualStyleBackColor = true;
        //
        // _exit
        //
        _exit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _exit.Location = new Point(626, 304);
        _exit.Name = "_exit";
        _exit.Size = new Size(98, 28);
        _exit.TabIndex = 10;
        _exit.Text = "Hủy";
        _exit.UseVisualStyleBackColor = true;
        _exit.DialogResult = DialogResult.Cancel;
        //
        // LoginDialog
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(736, 345);
        Controls.Add(_nameLabel);
        Controls.Add(_txtName);
        Controls.Add(_serverLabel);
        Controls.Add(_txtServer);
        Controls.Add(_advanced);
        Controls.Add(_authentication);
        Controls.Add(_consent);
        Controls.Add(_notice);
        Controls.Add(_login);
        Controls.Add(_exit);
        AcceptButton = _login;
        CancelButton = _exit;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginDialog";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kết nối máy chủ";
        _authentication.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_port).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private CheckBox _advanced;
    private CheckBox _manual;

    private Button _pairAgain;
    private Button _openInvite;

    private Label _nameLabel;
    private TextBox _txtName;
    private Label _serverLabel;
    private TextBox _txtServer;
    private Label _portLabel;
    private NumericUpDown _port;
    private GroupBox _authentication;
    private Label _myPinLabel;
    private TextBox _myPin;
    private Button _copy;
    private Label _pinLabel;
    private TextBox _serverPin;
    private Label _guide;
    private Label _consent;
    private Label _notice;
    private Button _login;
    private Button _exit;
}
