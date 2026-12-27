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
    [Fact]
    public void SearchDevices_NameMatch_ReturnsMatchingDevice()
    {
        DeviceManager manager = new();

        manager.AddDevice(new Device("D001", "Sensor A", "192.0.2.10"));
        manager.AddDevice(new Device("D002", "Sensor B", "192.0.2.11"));

        List<Device> results = manager.SearchDevices("sensor a");

        Assert.Single(results);
        Assert.Equal("D001", results[0].Id);
    }
    [Fact]
    public void SortDevicesByName_UnsortedDevices_ReturnsAlphabeticalOrder()
    {
        DeviceManager manager = new();

        manager.AddDevice(new Device("D002", "Sensor Z", "192.0.2.11"));
        manager.AddDevice(new Device("D001", "Sensor A", "192.0.2.10"));

        List<Device> sorted = manager.SortDevicesByName();

        Assert.Equal("Sensor A", sorted[0].Name);
        Assert.Equal("Sensor Z", sorted[1].Name);
    }
    [Fact]
    public void SortDevices_ById_ReturnsIdOrder()
    {
        DeviceManager manager = new();

        manager.AddDevice(new Device("D002", "Sensor A", "192.0.2.11"));
        manager.AddDevice(new Device("D001", "Sensor Z", "192.0.2.10"));

        List<Device> sorted = manager.SortDevices(new IdDeviceSorter());

        Assert.Equal("D001", sorted[0].Id);
        Assert.Equal("D002", sorted[1].Id);
        Assert.Equal("D002", manager.Devices[0].Id);
    }
}