namespace NetworkMonitor;

partial class ClientForm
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
        _adapterLabel = new Label();
        _cmbAdapters = new ComboBox();
        _btnLogout = new Button();
        _info = new GroupBox();
        _nameLabel = new Label();
        _identity = new Label();
        _ipLabel = new Label();
        _lblIp = new Label();
        _gatewayLabel = new Label();
        _lblGateway = new Label();
        _macLabel = new Label();
        _lblMac = new Label();
        _speedLabel = new Label();
        _lblSpeed = new Label();
        _updatedLabel = new Label();
        _lblLastUpdated = new Label();
        _maskLabel = new Label();
        _lblMask = new Label();
        _dnsLabel = new Label();
        _lblDns = new Label();
        _adapterStatus = new Label();
        _usage = new GroupBox();
        _lblDownloadCaption = new Label();
        _lblDownload = new Label();
        _totalDownloadLabel = new Label();
        _lblTotalDownload = new Label();
        _pingLabel = new Label();
        _lblPing = new Label();
        _lblUploadCaption = new Label();
        _lblUpload = new Label();
        _totalUploadLabel = new Label();
        _lblTotalUpload = new Label();
        _sourceLabel = new Label();
        _lblSource = new Label();
        _chartPanel = new GroupBox();
        _plot = new ScottPlot.WinForms.FormsPlot();
        _lblStatus = new Label();
        _info.SuspendLayout();
        _usage.SuspendLayout();
        _chartPanel.SuspendLayout();
        SuspendLayout();
        //
        // _adapterLabel
        //
        _adapterLabel.Location = new Point(12, 14);
        _adapterLabel.Name = "_adapterLabel";
        _adapterLabel.Size = new Size(82, 23);
        _adapterLabel.TabIndex = 0;
        _adapterLabel.AutoEllipsis = true;
        _adapterLabel.Text = "Card mạng";
        _adapterLabel.TextAlign = ContentAlignment.MiddleLeft;
        _adapterLabel.UseMnemonic = false;
        //
        // _cmbAdapters
        //
        _cmbAdapters.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _cmbAdapters.Location = new Point(99, 14);
        _cmbAdapters.Name = "_cmbAdapters";
        _cmbAdapters.Size = new Size(593, 23);
        _cmbAdapters.TabIndex = 1;
        _cmbAdapters.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbAdapters.FormattingEnabled = true;
        //
        // _btnLogout
        //
        _btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnLogout.Location = new Point(704, 11);
        _btnLogout.Name = "_btnLogout";
        _btnLogout.Size = new Size(124, 28);
        _btnLogout.TabIndex = 2;
        _btnLogout.Text = "Đổi máy chủ";
        _btnLogout.UseVisualStyleBackColor = true;
        //
        // _info
        //
        _info.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _info.Location = new Point(12, 50);
        _info.Name = "_info";
        _info.Size = new Size(816, 151);
        _info.TabIndex = 3;
        _info.TabStop = false;
        _info.Text = "Thông tin mạng";
        _info.Controls.Add(_nameLabel);
        _info.Controls.Add(_identity);
        _info.Controls.Add(_ipLabel);
        _info.Controls.Add(_lblIp);
        _info.Controls.Add(_gatewayLabel);
        _info.Controls.Add(_lblGateway);
        _info.Controls.Add(_macLabel);
        _info.Controls.Add(_lblMac);
        _info.Controls.Add(_speedLabel);
        _info.Controls.Add(_lblSpeed);
        _info.Controls.Add(_updatedLabel);
        _info.Controls.Add(_lblLastUpdated);
        _info.Controls.Add(_maskLabel);
        _info.Controls.Add(_lblMask);
        _info.Controls.Add(_dnsLabel);
        _info.Controls.Add(_lblDns);
        _info.Controls.Add(_adapterStatus);
        //
        // _nameLabel
        //
        _nameLabel.Location = new Point(14, 22);
        _nameLabel.Name = "_nameLabel";
        _nameLabel.Size = new Size(105, 23);
        _nameLabel.TabIndex = 0;
        _nameLabel.AutoEllipsis = true;
        _nameLabel.Text = "Tên hiển thị";
        _nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        _nameLabel.UseMnemonic = false;
        //
        // _identity
        //
        _identity.Location = new Point(124, 22);
        _identity.Name = "_identity";
        _identity.Size = new Size(241, 23);
        _identity.TabIndex = 1;
        _identity.AutoEllipsis = true;
        _identity.Text = "—";
        _identity.TextAlign = ContentAlignment.MiddleLeft;
        _identity.UseMnemonic = false;
        //
        // _ipLabel
        //
        _ipLabel.Location = new Point(14, 47);
        _ipLabel.Name = "_ipLabel";
        _ipLabel.Size = new Size(105, 23);
        _ipLabel.TabIndex = 2;
        _ipLabel.AutoEllipsis = true;
        _ipLabel.Text = "Địa chỉ IPv4";
        _ipLabel.TextAlign = ContentAlignment.MiddleLeft;
        _ipLabel.UseMnemonic = false;
        //
        // _lblIp
        //
        _lblIp.Location = new Point(124, 47);
        _lblIp.Name = "_lblIp";
        _lblIp.Size = new Size(241, 23);
        _lblIp.TabIndex = 3;
        _lblIp.AutoEllipsis = true;
        _lblIp.Text = "—";
        _lblIp.TextAlign = ContentAlignment.MiddleLeft;
        _lblIp.UseMnemonic = false;
        //
        // _gatewayLabel
        //
        _gatewayLabel.Location = new Point(14, 72);
        _gatewayLabel.Name = "_gatewayLabel";
        _gatewayLabel.Size = new Size(105, 23);
        _gatewayLabel.TabIndex = 4;
        _gatewayLabel.AutoEllipsis = true;
        _gatewayLabel.Text = "Gateway";
        _gatewayLabel.TextAlign = ContentAlignment.MiddleLeft;
        _gatewayLabel.UseMnemonic = false;
        //
        // _lblGateway
        //
        _lblGateway.Location = new Point(124, 72);
        _lblGateway.Name = "_lblGateway";
        _lblGateway.Size = new Size(241, 23);
        _lblGateway.TabIndex = 5;
        _lblGateway.AutoEllipsis = true;
        _lblGateway.Text = "—";
        _lblGateway.TextAlign = ContentAlignment.MiddleLeft;
        _lblGateway.UseMnemonic = false;
        //
        // _macLabel
        //
        _macLabel.Location = new Point(378, 22);
        _macLabel.Name = "_macLabel";
        _macLabel.Size = new Size(115, 23);
        _macLabel.TabIndex = 6;
        _macLabel.AutoEllipsis = true;
        _macLabel.Text = "Địa chỉ MAC";
        _macLabel.TextAlign = ContentAlignment.MiddleLeft;
        _macLabel.UseMnemonic = false;
        //
        // _lblMac
        //
        _lblMac.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblMac.Location = new Point(502, 22);
        _lblMac.Name = "_lblMac";
        _lblMac.Size = new Size(302, 23);
        _lblMac.TabIndex = 7;
        _lblMac.AutoEllipsis = true;
        _lblMac.Text = "—";
        _lblMac.TextAlign = ContentAlignment.MiddleLeft;
        _lblMac.UseMnemonic = false;
        //
        // _speedLabel
        //
        _speedLabel.Location = new Point(378, 47);
        _speedLabel.Name = "_speedLabel";
        _speedLabel.Size = new Size(115, 23);
        _speedLabel.TabIndex = 8;
        _speedLabel.AutoEllipsis = true;
        _speedLabel.Text = "Tốc độ liên kết";
        _speedLabel.TextAlign = ContentAlignment.MiddleLeft;
        _speedLabel.UseMnemonic = false;
        //
        // _lblSpeed
        //
        _lblSpeed.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSpeed.Location = new Point(502, 47);
        _lblSpeed.Name = "_lblSpeed";
        _lblSpeed.Size = new Size(302, 23);
        _lblSpeed.TabIndex = 9;
        _lblSpeed.AutoEllipsis = true;
        _lblSpeed.Text = "—";
        _lblSpeed.TextAlign = ContentAlignment.MiddleLeft;
        _lblSpeed.UseMnemonic = false;
        //
        // _updatedLabel
        //
        _updatedLabel.Location = new Point(378, 72);
        _updatedLabel.Name = "_updatedLabel";
        _updatedLabel.Size = new Size(115, 23);
        _updatedLabel.TabIndex = 10;
        _updatedLabel.AutoEllipsis = true;
        _updatedLabel.Text = "Cập nhật lúc";
        _updatedLabel.TextAlign = ContentAlignment.MiddleLeft;
        _updatedLabel.UseMnemonic = false;
        //
        // _lblLastUpdated
        //
        _lblLastUpdated.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblLastUpdated.Location = new Point(502, 72);
        _lblLastUpdated.Name = "_lblLastUpdated";
        _lblLastUpdated.Size = new Size(302, 23);
        _lblLastUpdated.TabIndex = 11;
        _lblLastUpdated.AutoEllipsis = true;
        _lblLastUpdated.Text = "—";
        _lblLastUpdated.TextAlign = ContentAlignment.MiddleLeft;
        _lblLastUpdated.UseMnemonic = false;
        //
        // _maskLabel
        //
        _maskLabel.Location = new Point(14, 97);
        _maskLabel.Name = "_maskLabel";
        _maskLabel.Size = new Size(105, 23);
        _maskLabel.TabIndex = 12;
        _maskLabel.AutoEllipsis = true;
        _maskLabel.Text = "Subnet mask";
        _maskLabel.TextAlign = ContentAlignment.MiddleLeft;
        _maskLabel.UseMnemonic = false;
        //
        // _lblMask
        //
        _lblMask.Location = new Point(124, 97);
        _lblMask.Name = "_lblMask";
        _lblMask.Size = new Size(241, 23);
        _lblMask.TabIndex = 13;
        _lblMask.AutoEllipsis = true;
        _lblMask.Text = "—";
        _lblMask.TextAlign = ContentAlignment.MiddleLeft;
        _lblMask.UseMnemonic = false;
        //
        // _dnsLabel
        //
        _dnsLabel.Location = new Point(378, 97);
        _dnsLabel.Name = "_dnsLabel";
        _dnsLabel.Size = new Size(115, 23);
        _dnsLabel.TabIndex = 14;
        _dnsLabel.AutoEllipsis = true;
        _dnsLabel.Text = "DNS IPv4";
        _dnsLabel.TextAlign = ContentAlignment.MiddleLeft;
        _dnsLabel.UseMnemonic = false;
        //
        // _lblDns
        //
        _lblDns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblDns.Location = new Point(502, 97);
        _lblDns.Name = "_lblDns";
        _lblDns.Size = new Size(302, 23);
        _lblDns.TabIndex = 15;
        _lblDns.AutoEllipsis = true;
        _lblDns.Text = "—";
        _lblDns.TextAlign = ContentAlignment.MiddleLeft;
        _lblDns.UseMnemonic = false;
        //
        // _adapterStatus
        //
        _adapterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _adapterStatus.Location = new Point(14, 122);
        _adapterStatus.Name = "_adapterStatus";
        _adapterStatus.Size = new Size(790, 23);
        _adapterStatus.TabIndex = 16;
        _adapterStatus.AutoEllipsis = true;
        _adapterStatus.Text = "Đang chọn card mạng…";
        _adapterStatus.TextAlign = ContentAlignment.MiddleLeft;
        _adapterStatus.UseMnemonic = false;
        //
        // _usage
        //
        _usage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _usage.Location = new Point(12, 211);
        _usage.Name = "_usage";
        _usage.Size = new Size(816, 101);
        _usage.TabIndex = 4;
        _usage.TabStop = false;
        _usage.Text = "Thống kê lưu lượng";
        _usage.Controls.Add(_lblDownloadCaption);
        _usage.Controls.Add(_lblDownload);
        _usage.Controls.Add(_totalDownloadLabel);
        _usage.Controls.Add(_lblTotalDownload);
        _usage.Controls.Add(_pingLabel);
        _usage.Controls.Add(_lblPing);
        _usage.Controls.Add(_lblUploadCaption);
        _usage.Controls.Add(_lblUpload);
        _usage.Controls.Add(_totalUploadLabel);
        _usage.Controls.Add(_lblTotalUpload);
        _usage.Controls.Add(_sourceLabel);
        _usage.Controls.Add(_lblSource);
        //
        // _lblDownloadCaption
        //
        _lblDownloadCaption.Location = new Point(14, 21);
        _lblDownloadCaption.Name = "_lblDownloadCaption";
        _lblDownloadCaption.Size = new Size(105, 23);
        _lblDownloadCaption.TabIndex = 0;
        _lblDownloadCaption.AutoEllipsis = true;
        _lblDownloadCaption.Text = "Tải xuống";
        _lblDownloadCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblDownloadCaption.UseMnemonic = false;
        //
        // _lblDownload
        //
        _lblDownload.Location = new Point(124, 21);
        _lblDownload.Name = "_lblDownload";
        _lblDownload.Size = new Size(241, 23);
        _lblDownload.TabIndex = 1;
        _lblDownload.AutoEllipsis = true;
        _lblDownload.Text = "0 B/s";
        _lblDownload.TextAlign = ContentAlignment.MiddleLeft;
        _lblDownload.UseMnemonic = false;
        //
        // _totalDownloadLabel
        //
        _totalDownloadLabel.Location = new Point(14, 46);
        _totalDownloadLabel.Name = "_totalDownloadLabel";
        _totalDownloadLabel.Size = new Size(105, 23);
        _totalDownloadLabel.TabIndex = 2;
        _totalDownloadLabel.AutoEllipsis = true;
        _totalDownloadLabel.Text = "Tổng tải xuống";
        _totalDownloadLabel.TextAlign = ContentAlignment.MiddleLeft;
        _totalDownloadLabel.UseMnemonic = false;
        //
        // _lblTotalDownload
        //
        _lblTotalDownload.Location = new Point(124, 46);
        _lblTotalDownload.Name = "_lblTotalDownload";
        _lblTotalDownload.Size = new Size(241, 23);
        _lblTotalDownload.TabIndex = 3;
        _lblTotalDownload.AutoEllipsis = true;
        _lblTotalDownload.Text = "0 B";
        _lblTotalDownload.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalDownload.UseMnemonic = false;
        //
        // _pingLabel
        //
        _pingLabel.Location = new Point(14, 71);
        _pingLabel.Name = "_pingLabel";
        _pingLabel.Size = new Size(105, 23);
        _pingLabel.TabIndex = 4;
        _pingLabel.AutoEllipsis = true;
        _pingLabel.Text = "Ping";
        _pingLabel.TextAlign = ContentAlignment.MiddleLeft;
        _pingLabel.UseMnemonic = false;
        //
        // _lblPing
        //
        _lblPing.Location = new Point(124, 71);
        _lblPing.Name = "_lblPing";
        _lblPing.Size = new Size(241, 23);
        _lblPing.TabIndex = 5;
        _lblPing.AutoEllipsis = true;
        _lblPing.Text = "—";
        _lblPing.TextAlign = ContentAlignment.MiddleLeft;
        _lblPing.UseMnemonic = false;
        //
        // _lblUploadCaption
        //
        _lblUploadCaption.Location = new Point(378, 21);
        _lblUploadCaption.Name = "_lblUploadCaption";
        _lblUploadCaption.Size = new Size(115, 23);
        _lblUploadCaption.TabIndex = 6;
        _lblUploadCaption.AutoEllipsis = true;
        _lblUploadCaption.Text = "Tải lên";
        _lblUploadCaption.TextAlign = ContentAlignment.MiddleLeft;
        _lblUploadCaption.UseMnemonic = false;
        //
        // _lblUpload
        //
        _lblUpload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblUpload.Location = new Point(502, 21);
        _lblUpload.Name = "_lblUpload";
        _lblUpload.Size = new Size(302, 23);
        _lblUpload.TabIndex = 7;
        _lblUpload.AutoEllipsis = true;
        _lblUpload.Text = "0 B/s";
        _lblUpload.TextAlign = ContentAlignment.MiddleLeft;
        _lblUpload.UseMnemonic = false;
        //
        // _totalUploadLabel
        //
        _totalUploadLabel.Location = new Point(378, 46);
        _totalUploadLabel.Name = "_totalUploadLabel";
        _totalUploadLabel.Size = new Size(115, 23);
        _totalUploadLabel.TabIndex = 8;
        _totalUploadLabel.AutoEllipsis = true;
        _totalUploadLabel.Text = "Tổng tải lên";
        _totalUploadLabel.TextAlign = ContentAlignment.MiddleLeft;
        _totalUploadLabel.UseMnemonic = false;
        //
        // _lblTotalUpload
        //
        _lblTotalUpload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblTotalUpload.Location = new Point(502, 46);
        _lblTotalUpload.Name = "_lblTotalUpload";
        _lblTotalUpload.Size = new Size(302, 23);
        _lblTotalUpload.TabIndex = 9;
        _lblTotalUpload.AutoEllipsis = true;
        _lblTotalUpload.Text = "0 B";
        _lblTotalUpload.TextAlign = ContentAlignment.MiddleLeft;
        _lblTotalUpload.UseMnemonic = false;
        //
        // _sourceLabel
        //
        _sourceLabel.Location = new Point(378, 71);
        _sourceLabel.Name = "_sourceLabel";
        _sourceLabel.Size = new Size(115, 23);
        _sourceLabel.TabIndex = 10;
        _sourceLabel.AutoEllipsis = true;
        _sourceLabel.Text = "Nguồn đo";
        _sourceLabel.TextAlign = ContentAlignment.MiddleLeft;
        _sourceLabel.UseMnemonic = false;
        //
        // _lblSource
        //
        _lblSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _lblSource.Location = new Point(502, 71);
        _lblSource.Name = "_lblSource";
        _lblSource.Size = new Size(302, 23);
        _lblSource.TabIndex = 11;
        _lblSource.AutoEllipsis = true;
        _lblSource.Text = "—";
        _lblSource.TextAlign = ContentAlignment.MiddleLeft;
        _lblSource.UseMnemonic = false;
        //
        // _chartPanel
        //
        _chartPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _chartPanel.Location = new Point(12, 322);
        _chartPanel.Name = "_chartPanel";
        _chartPanel.Size = new Size(816, 233);
        _chartPanel.TabIndex = 5;
        _chartPanel.TabStop = false;
        _chartPanel.Text = "Biểu đồ băng thông (60 mẫu gần nhất)";
        _chartPanel.Controls.Add(_plot);
        //
        // _plot
        //
        _plot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _plot.Location = new Point(10, 21);
        _plot.Name = "_plot";
        _plot.Size = new Size(796, 202);
        _plot.TabIndex = 0;
        //
        // _lblStatus
        //
        _lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _lblStatus.Location = new Point(12, 565);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(816, 25);
        _lblStatus.TabIndex = 6;
        _lblStatus.AutoEllipsis = true;
        _lblStatus.Text = "Đang chuẩn bị kết nối…";
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        _lblStatus.UseMnemonic = false;
        _lblStatus.BorderStyle = BorderStyle.Fixed3D;
        //
        // ClientForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(840, 600);
        Controls.Add(_adapterLabel);
        Controls.Add(_cmbAdapters);
        Controls.Add(_btnLogout);
        Controls.Add(_info);
        Controls.Add(_usage);
        Controls.Add(_chartPanel);
        Controls.Add(_lblStatus);
        MinimumSize = new Size(730, 510);
        Name = "ClientForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Network Monitor - Client";
        _chartPanel.ResumeLayout(false);
        _usage.ResumeLayout(false);
        _info.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label _adapterLabel;
    private ComboBox _cmbAdapters;
    private Button _btnLogout;
    private GroupBox _info;
    private Label _nameLabel;
    private Label _identity;
    private Label _ipLabel;
    private Label _lblIp;
    private Label _gatewayLabel;
    private Label _lblGateway;
    private Label _macLabel;
    private Label _lblMac;
    private Label _speedLabel;
    private Label _lblSpeed;
    private Label _updatedLabel;
    private Label _lblLastUpdated;
    private Label _maskLabel;
    private Label _lblMask;
    private Label _dnsLabel;
    private Label _lblDns;
    private Label _adapterStatus;
    private GroupBox _usage;
    private Label _lblDownloadCaption;
    private Label _lblDownload;
    private Label _totalDownloadLabel;
    private Label _lblTotalDownload;
    private Label _pingLabel;
    private Label _lblPing;
    private Label _lblUploadCaption;
    private Label _lblUpload;
    private Label _totalUploadLabel;
    private Label _lblTotalUpload;
    private Label _sourceLabel;
    private Label _lblSource;
    private GroupBox _chartPanel;
    private ScottPlot.WinForms.FormsPlot _plot;
    private Label _lblStatus;
}
