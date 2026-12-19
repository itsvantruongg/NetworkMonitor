using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace NetworkMonitor;

// Chỉ lưu khóa riêng trong kho khóa của tài khoản hiện tại, không thêm CA vào Trusted Root.
internal static class DeviceCertificate
{
    internal const string ServerUsage = "1.3.6.1.5.5.7.3.1";
    internal const string ClientUsage = "1.3.6.1.5.5.7.3.2";

    public static string Pin(X509Certificate certificate) =>
        certificate.GetCertHashString(HashAlgorithmName.SHA256);

    public static bool IsPin(string? value) =>
        value is { Length: 64 } && value.All(char.IsAsciiHexDigit);

    public static X509Certificate2 Load(bool server)
    {
        string name = server ? "NetworkMonitor.Server" : "NetworkMonitor.Client";
        using var store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
        store.Open(OpenFlags.ReadWrite);
        var now = DateTime.Now;
        var existing = store.Certificates.Find(X509FindType.FindBySubjectDistinguishedName,
            "CN=" + name, false).OfType<X509Certificate2>()
            .Where(c => c.HasPrivateKey && ValidFor(c, server, now))
            .OrderByDescending(c => c.NotAfter).FirstOrDefault();
        if (existing != null) return existing;

        using var generated = Create(server, name);
        var encoded = generated.Export(X509ContentType.Pkcs12);
        try
        {
            var certificate = new X509Certificate2(encoded, (string?)null,
                X509KeyStorageFlags.UserKeySet | X509KeyStorageFlags.PersistKeySet);
            store.Add(certificate);
            return certificate;
        }
        finally { CryptographicOperations.ZeroMemory(encoded); }
    }

    internal static X509Certificate2 Create(bool server, string name)
    {
        using var key = RSA.Create(3072);
        var request = new CertificateRequest("CN=" + name, key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));
        request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
            new OidCollection { new Oid(server ? ServerUsage : ClientUsage) }, true));
        var now = DateTimeOffset.UtcNow;
        return request.CreateSelfSigned(now.AddMinutes(-5), now.AddYears(1));
    }

    // Kiểm tra vai trò và thời hạn. Luồng kết nối xử lý việc đối chiếu chứng chỉ đã lưu.
    public static bool ValidFor(X509Certificate2 cert, bool server, DateTime now) =>
        now >= cert.NotBefore && now < cert.NotAfter &&
        cert.Extensions.OfType<X509EnhancedKeyUsageExtension>().Any(ext =>
            ext.EnhancedKeyUsages.Cast<Oid>().Any(oid => oid.Value == (server ? ServerUsage : ClientUsage)));
}
