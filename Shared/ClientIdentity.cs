namespace NetworkMonitor;

public static class ClientIdentity
{
    /// <summary>ID ổn định của máy Client để nhận diện thiết bị khi đăng nhập lại.</summary>
    public static string GetOrCreate()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkMonitorTool");
        string file = Path.Combine(folder, "client-id.txt");
        try
        {
            Directory.CreateDirectory(folder);
            if (File.Exists(file))
            {
                string saved = File.ReadAllText(file).Trim();
                if (Guid.TryParse(saved, out var id)) return id.ToString("N");
            }

            string created = Guid.NewGuid().ToString("N");
            File.WriteAllText(file, created);
            return created;
        }
        catch
        {
            // Trường hợp máy bị khóa quyền ghi AppData, vẫn cho phép chạy trong phiên hiện tại.
            return Guid.NewGuid().ToString("N");
        }
    }
}
