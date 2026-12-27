namespace IoTDeviceMonitor;

public class DeviceManager
{
    private readonly List<Device> devices = new();

    public IReadOnlyList<Device> Devices => devices.AsReadOnly();

    public bool AddDevice(Device device)
    {
        ArgumentNullException.ThrowIfNull(device);

        foreach (Device existing in devices)
        {
            if (string.Equals(existing.Id, device.Id, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(existing.IpAddress, device.IpAddress, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        devices.Add(device);
        return true;
    }
    public List<Device> SearchDevices(string query)
    {
        List<Device> results = new();

        if (string.IsNullOrWhiteSpace(query))
            return results;

        query = query.Trim();

        foreach (Device device in devices)
        {
            if (device.Id.Equals(query, StringComparison.OrdinalIgnoreCase) ||
                device.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(device);
            }
        }

        return results;
    }

    public List<Device> SortDevices(IDeviceSorter sorter)
    {
        ArgumentNullException.ThrowIfNull(sorter);

        return sorter.Sort(new List<Device>(devices));
    }

    public List<Device> SortDevicesByName()
    {
        return SortDevices(new NameDeviceSorter());
    }

    internal void RemoveDevice(Device device)
    {
        devices.Remove(device);
    }

}