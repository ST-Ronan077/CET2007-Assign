using IoTDeviceMonitor;

namespace IoTDeviceMonitor.Tests;

public class DeviceTests
{
    [Fact]
    public void UpdateStatus_Online_ChangesStatus()
    {
        Device device = new("D001", "Sensor A", "192.0.2.10");

        device.UpdateStatus(DeviceStatus.Online);

        Assert.Equal(DeviceStatus.Online, device.Status);
    }
    [Fact]
    public void Device_JsonRoundTrip_PreservesStatus()
    {
        Device device = new("D001", "Sensor A", "192.0.2.10");
        device.UpdateStatus(DeviceStatus.Online);

        string json = System.Text.Json.JsonSerializer.Serialize(device);

        Device? restored =
            System.Text.Json.JsonSerializer.Deserialize<Device>(json);

        Assert.NotNull(restored);
        Assert.Equal(device.Id, restored.Id);
        Assert.Equal(DeviceStatus.Online, restored.Status);
    }
    [Fact]
    public void Constructor_InvalidIp_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Device("D001", "Sensor A", "invalid-ip"));
    }
}