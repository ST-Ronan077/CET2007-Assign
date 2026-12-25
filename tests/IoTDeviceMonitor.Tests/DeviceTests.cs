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
}