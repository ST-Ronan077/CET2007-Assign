namespace IoTDeviceMonitor;

public class Device
{
    public string Id { get; }
    public string Name { get; }
    public string IpAddress { get; }
    public DeviceStatus Status { get; private set; }

    public Device(string id, string name, string ipAddress,
     DeviceStatus status = DeviceStatus.Offline)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(ipAddress);

        Id = id.Trim();
        Name = name.Trim();
        IpAddress = ipAddress.Trim();

        UpdateStatus(status);
    }
    public void UpdateStatus(DeviceStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
    }
}