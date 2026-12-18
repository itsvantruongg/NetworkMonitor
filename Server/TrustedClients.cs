using System.Text.Json;

namespace NetworkMonitor;

internal sealed record Approval(string Name, DateTimeOffset? ApprovedAt);

internal sealed class TrustedClients
{
    private readonly string _path;
    private readonly object _gate = new();
    private Dictionary<string, Approval> _clients = new();
    public const int Capacity = 128;

    public TrustedClients(string directory)
    {
        _path = Path.Combine(directory, "allowed.json");
        if (!File.Exists(_path)) return;
        var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllBytes(_path));
        if (data == null || data.Count > Capacity)
            throw new InvalidDataException("Danh sách chứng chỉ bị lỗi. Không thể bật máy chủ.");
        foreach (var (pin, value) in data)
        {
            // Bản cũ chỉ lưu tên. Không suy đoán ngày duyệt từ ngày sửa tệp.
            var approval = value.ValueKind == JsonValueKind.String
                ? new Approval(value.GetString()!, null) : value.Deserialize<Approval>();
            if (approval == null || !Valid(pin, approval.Name))
                throw new InvalidDataException("Thông tin chứng chỉ không hợp lệ.");
            _clients.Add(pin, approval);
        }
    }

    public string? Find(string id) { lock (_gate) return _clients.GetValueOrDefault(id)?.Name; }

    public KeyValuePair<string, Approval>[] List()
    {
        lock (_gate) return _clients.OrderBy(item => item.Value.Name).ToArray();
    }

    private static bool Valid(string pin, string name) => DeviceCertificate.IsPin(pin)
        && SecureChannel.TextOk(name, 48) && !string.IsNullOrWhiteSpace(name);

    public void Save(string pin, string? name)
    {
        lock (_gate)
        {
            var updated = new Dictionary<string, Approval>(_clients);
            if (name == null) updated.Remove(pin);
            else
            {
                if (!Valid(pin, name)) throw new ArgumentException("Kiểm tra tên và mã SHA-256 gồm 64 ký tự.");
                updated[pin] = new(name, DateTimeOffset.UtcNow);
                if (updated.Count > Capacity) throw new InvalidOperationException("Đã đủ 128 thiết bị.");
            }
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            string tmp = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(tmp, JsonSerializer.SerializeToUtf8Bytes(updated));
                File.Move(tmp, _path, true);
                _clients = updated;
            }
            finally { if (File.Exists(tmp)) File.Delete(tmp); }
        }
    }
}
