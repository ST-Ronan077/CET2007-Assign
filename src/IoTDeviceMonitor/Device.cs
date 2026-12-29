using System.Net;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$deviceType")]
[JsonDerivedType(typeof(SensorDevice), "sensor")]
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

        if (!IPAddress.TryParse(ipAddress.Trim(), out IPAddress? address))
        {
            throw new ArgumentException("Invalid IP address.", nameof(ipAddress));
        }

        Id = id.Trim();
        Name = name.Trim();
        IpAddress = address.ToString();

        UpdateStatus(status);
    }
    public void UpdateStatus(DeviceStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        Status = status;
    }
}