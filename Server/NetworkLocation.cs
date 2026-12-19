using System.Runtime.InteropServices;

namespace NetworkMonitor;

// Network List Manager của Windows. Danh mục mạng gắn với đúng card, không suy ra từ địa chỉ IP.
internal sealed record NetworkLocation(Guid Id, int Category)
{
    public bool IsPrivate => Category is 1 or 2; // Private, DomainAuthenticated

    public static NetworkLocation? Read(string adapter)
    {
        if (!Guid.TryParse(adapter, out var id)) return null;
        try
        {
            var type = Type.GetTypeFromCLSID(new Guid("DCB00C01-570F-4A9B-8D69-199FDBA5723B"));
            dynamic manager = Activator.CreateInstance(type!)!;
            NetworkLocation? result = null;
            foreach (INetworkConnection connection in manager.GetNetworkConnections())
            {
                if (connection.GetAdapterId() != id || !connection.IsConnected) continue;
                var network = connection.GetNetwork();
                var current = new NetworkLocation(network.GetNetworkId(), network.GetCategory());
                if (result != null && result != current) return null;
                result = current;
            }
            return result;
        }
        catch (Exception) { return null; }
    }

    // Thứ tự phương thức theo netlistmgr.h. GUID cần đọc qua interface COM có kiểu.
    [ComImport, Guid("DCB00005-570F-4A9B-8D69-199FDBA5723B"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface INetworkConnection
    {
        INetwork GetNetwork();
        bool IsConnectedToInternet { [return: MarshalAs(UnmanagedType.VariantBool)] get; }
        bool IsConnected { [return: MarshalAs(UnmanagedType.VariantBool)] get; }
        int GetConnectivity();
        Guid GetConnectionId();
        Guid GetAdapterId();
    }

    [ComImport, Guid("DCB00002-570F-4A9B-8D69-199FDBA5723B"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
    private interface INetwork
    {
        string GetName();
        void SetName(string value);
        string GetDescription();
        void SetDescription(string value);
        Guid GetNetworkId();
        int GetDomainType();
        object GetNetworkConnections();
        void GetTimeCreatedAndConnected(out uint a, out uint b, out uint c, out uint d);
        bool IsConnectedToInternet { [return: MarshalAs(UnmanagedType.VariantBool)] get; }
        bool IsConnected { [return: MarshalAs(UnmanagedType.VariantBool)] get; }
        int GetConnectivity();
        int GetCategory();
    }
}
