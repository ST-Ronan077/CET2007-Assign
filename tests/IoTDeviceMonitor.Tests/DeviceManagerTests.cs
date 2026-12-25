using IoTDeviceMonitor;

namespace IoTDeviceMonitor.Tests;

public class DeviceManagerTests
{
    [Fact]
    public void AddDevice_DuplicateId_ReturnsFalse()
    {
        DeviceManager manager = new();

        Device first = new("D001", "Sensor A", "192.0.2.10");
        Device duplicate = new("D001", "Sensor B", "192.0.2.11");

        Assert.True(manager.AddDevice(first));
        Assert.False(manager.AddDevice(duplicate));
        Assert.Single(manager.Devices);
    }
    [Fact]
    public void AddDevice_DuplicateIp_ReturnsFalse()
    {
        DeviceManager manager = new();

        Device first = new("D001", "Sensor A", "192.0.2.10");
        Device duplicate = new("D002", "Sensor B", "192.0.2.10");

        Assert.True(manager.AddDevice(first));
        Assert.False(manager.AddDevice(duplicate));
        Assert.Single(manager.Devices);
    }
}