using IoTDeviceMonitor;

namespace IoTDeviceMonitor.Tests;

public class DeviceMonitorFacadeTests
{
    [Fact]
    public void AddDevice_SaveFails_RemovesDeviceFromManager()
    {
        DeviceManager manager = new();
        DeviceStorage storage = new();
        ActivityLogger logger = new(Path.GetTempPath());

        DeviceMonitorFacade facade = new(
            manager,
            storage,
            logger,
            Path.GetTempPath());

        Device device = new("D001", "Sensor A", "192.0.2.10");

        Exception? error = Record.Exception(() =>
            facade.AddDevice(device, out _));

        Assert.True(error is IOException or UnauthorizedAccessException);
        Assert.Empty(manager.Devices);
    }
}