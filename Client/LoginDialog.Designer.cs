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
        components = new System.ComponentModel.Container();
        nameLabel = new Label();
        _txtName = new TextBox();
        serverLabel = new Label();
        _txtServer = new TextBox();
        hintLabel = new Label();
        btnConnect = new Button();
        btnExit = new Button();
        SuspendLayout();
        // nameLabel
        nameLabel.Location = new Point(16, 17);
        nameLabel.Size = new Size(103, 23);
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 0;
        nameLabel.Text = "Tên hiển thị";
        nameLabel.AutoEllipsis = true;
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameLabel.UseMnemonic = false;
        // _txtName
        _txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtName.Location = new Point(124, 17);
        _txtName.Size = new Size(310, 23);
        _txtName.Name = "_txtName";
        _txtName.TabIndex = 1;
        // serverLabel
        serverLabel.Location = new Point(16, 54);
        serverLabel.Size = new Size(103, 23);
        serverLabel.Name = "serverLabel";
        serverLabel.TabIndex = 2;
        serverLabel.Text = "IP máy chủ";
        serverLabel.AutoEllipsis = true;
        serverLabel.TextAlign = ContentAlignment.MiddleLeft;
        serverLabel.UseMnemonic = false;
        // _txtServer
        _txtServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtServer.Location = new Point(124, 54);
        _txtServer.Size = new Size(310, 23);
        _txtServer.Name = "_txtServer";
        _txtServer.TabIndex = 3;
        // hintLabel
        hintLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        hintLabel.Location = new Point(16, 86);
        hintLabel.Size = new Size(418, 40);
        hintLabel.Name = "hintLabel";
        hintLabel.TabIndex = 4;
        hintLabel.Text = "Dùng 127.0.0.1 khi chạy cùng máy. Khi kết nối từ máy khác, nhập IP hoặc tên của máy chủ trong mạng.";
        hintLabel.AutoEllipsis = true;
        hintLabel.TextAlign = ContentAlignment.MiddleLeft;
        hintLabel.UseMnemonic = false;
        // btnConnect
        btnConnect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnConnect.Location = new Point(215, 138);
        btnConnect.Size = new Size(108, 32);
        btnConnect.Name = "btnConnect";
        btnConnect.TabIndex = 5;
        btnConnect.Text = "Kết nối";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += Connect_Click;
        // btnExit
        btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnExit.Location = new Point(334, 138);
        btnExit.Size = new Size(100, 32);
        btnExit.Name = "btnExit";
        btnExit.TabIndex = 6;
        btnExit.Text = "Thoát";
        btnExit.DialogResult = DialogResult.Cancel;
        btnExit.UseVisualStyleBackColor = true;
        // LoginDialog
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(454, 187);
        Name = "LoginDialog";
        Text = "Kết nối máy chủ";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = btnConnect;
        CancelButton = btnExit;
        Controls.Add(nameLabel);
        Controls.Add(_txtName);
        Controls.Add(serverLabel);
        Controls.Add(_txtServer);
        Controls.Add(hintLabel);
        Controls.Add(btnConnect);
        Controls.Add(btnExit);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label nameLabel;
    private TextBox _txtName;
    private Label serverLabel;
    private TextBox _txtServer;
    private Label hintLabel;
    private Button btnConnect;
    private Button btnExit;
}
