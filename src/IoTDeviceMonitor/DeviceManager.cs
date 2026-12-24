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
}