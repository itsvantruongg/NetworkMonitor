namespace NetworkMonitor;

// Chỉ luồng đọc của phiên TLS sở hữu bộ đệm. Không sửa danh sách đã chuyển cho UI.
internal sealed class ConnectionAssembler
{
    private ConnectionPage? _pending;
    private AdapterSample[]? _otherAdapters;
    private ConnectionPage? _published;
    private List<NetworkConnectionItem> _buffer = new();
    private List<NetworkConnectionItem> _complete = new();
    private long _lastSequence;
    private long _started;

    // Dữ liệu từng khung đã được SecureChannel.Valid kiểm tra.
    public ClientTelemetry Accept(ClientTelemetry sample)
    {
        if (sample.OtherAdapters != null) _otherAdapters = sample.OtherAdapters;
        else if (sample.Automatic.HasValue) sample = sample with { OtherAdapters = _otherAdapters };
        if (sample.ConnectionCount == null)
        {
            _pending = _published = null;
            _buffer = new();
            _complete = new();
            return sample;
        }
        if (sample.Page is { } page)
        {
            if (_pending == null)
            {
                if (page.Offset != 0 || page.Sequence <= _lastSequence)
                    throw new InvalidDataException("Sai thứ tự lần đo kết nối.");
                _started = Environment.TickCount64;
                _lastSequence = page.Sequence;
                _pending = page;
            }
            if (page != (_pending with { Offset = _buffer.Count }) || Environment.TickCount64 - _started > 60000)
                throw new InvalidDataException("Trang kết nối không liên tục hoặc quá hạn.");
            _buffer.AddRange(sample.Connections);
            if (_buffer.Count == Math.Min(page.Total, NetworkProtocol.MaxConnections))
            {
                _published = _pending;
                _complete = _buffer;
                _pending = null;
                _buffer = new();
            }
        }
        else if (_pending != null || _published == null)
            throw new InvalidDataException("Thiếu trang kết nối.");

        return sample with { Published = _published, Connections = _complete,
            Page = _pending == null ? null : _pending with { Offset = _buffer.Count } };
    }
}
