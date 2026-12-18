namespace NetworkMonitor;

// Mỗi phiên TLS có con trỏ riêng. Các danh sách đã công bố không bị sửa tại chỗ.
internal sealed class ConnectionPageSender
{
    private ClientTelemetry? _sending;
    private long _sent;
    private int _offset;
    public bool HasMore => _sending != null;

    public ClientTelemetry Next(ClientTelemetry latest)
    {
        if (latest.Published == null)
        {
            _sending = null;
            _offset = 0;
            return latest;
        }
        if (_sending == null && latest.Published.Sequence > _sent) _sending = latest;
        if (_sending == null) return latest with { Connections = new() };

        // Tiếp tục lần chụp đang gửi, đồng thời cập nhật tốc độ và ping mới nhất.
        var page = _sending.Published! with { Offset = _offset };
        int limit = Math.Min(page.Total, NetworkProtocol.MaxConnections);
        var rows = _sending.Connections.GetRange(_offset, Math.Min(limit - _offset, NetworkProtocol.PageSize));
        _offset += rows.Count;
        if (_offset == limit)
        {
            _sent = page.Sequence;
            _sending = null;
            _offset = 0;
        }
        return latest with { Page = page, Connections = rows };
    }
}
