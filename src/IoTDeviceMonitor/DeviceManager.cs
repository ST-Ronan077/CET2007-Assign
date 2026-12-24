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

    public List<Device> SortDevicesByName()
    {
        List<Device> sorted = new(devices);

        for (int i = 0; i < sorted.Count - 1; i++)
        {
            int smallest = i;

            for (int j = i + 1; j < sorted.Count; j++)
            {
                if (string.Compare(sorted[j].Name, sorted[smallest].Name,
                    StringComparison.OrdinalIgnoreCase) < 0)
                {
                    smallest = j;
                }
            }

            (sorted[i], sorted[smallest]) = (sorted[smallest], sorted[i]);
        }

        return sorted;
    }
}