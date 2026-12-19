using System.Net;
using System.Security.Cryptography;
using System.Text.Json;

namespace NetworkMonitor;

// Chỉ ghi khi TcpListener khởi động thành công. Tệp cũ chưa lưu chế độ tự nhận.
internal sealed record ListenerSettings(string AdapterId, string Address, int Prefix, int Port,
    string Source, string ServerPin, string Profile, bool? Automatic = null, NetworkLocation? Location = null)
{
    private static readonly byte[] Purpose = "NetworkMonitor.Server.listener.v1"u8.ToArray();

    internal static ListenerSettings? Load(string path)
    {
        if (!File.Exists(path)) return null;
        using var file = File.OpenRead(path);
        if (file.Length is < 1 or > 16384) throw new InvalidDataException();
        var encrypted = new byte[(int)file.Length];
        file.ReadExactly(encrypted);
        var bytes = ProtectedData.Unprotect(encrypted, Purpose, DataProtectionScope.CurrentUser);
        return JsonSerializer.Deserialize<ListenerSettings>(bytes) ?? throw new InvalidDataException();
    }

    internal void Save(string path)
    {
        var data = ProtectedData.Protect(JsonSerializer.SerializeToUtf8Bytes(this), Purpose, DataProtectionScope.CurrentUser);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string tmp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(tmp, data);
            File.Move(tmp, path, true);
        }
        finally { if (File.Exists(tmp)) File.Delete(tmp); }
    }

    internal bool Matches(string id, IPAddress address, int prefix, string pin, string? profile) =>
        AdapterId == id && Address == address.ToString() && Prefix == prefix && Port is >= 1024 and <= 65535 &&
        !string.IsNullOrWhiteSpace(Source) && ServerPin == pin && profile != null && Profile == profile;
}
