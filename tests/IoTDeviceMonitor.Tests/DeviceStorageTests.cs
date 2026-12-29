using IoTDeviceMonitor;
using System.Text.Json;

namespace IoTDeviceMonitor.Tests;

public class DeviceStorageTests
{
    [Fact]
    public void Load_MissingFile_ReturnsEmptyList()
    {
        DeviceStorage storage = new();

        string path = Path.Combine(
            Path.GetTempPath(),
            $"missing-{Guid.NewGuid():N}.json");

        List<Device> devices = storage.Load(path);

        Assert.Empty(devices);
    }
    [Fact]
    public void Load_InvalidJson_ThrowsJsonException()
    {
        DeviceStorage storage = new();

        string path = Path.Combine(
            Path.GetTempPath(),
            $"invalid-{Guid.NewGuid():N}.json");

        try
        {
            File.WriteAllText(path, "{ invalid json");

            Assert.Throws<JsonException>(() => storage.Load(path));
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
    [Fact]
    public void SaveAndLoad_SensorDevice_PreservesDetails()
    {
        DeviceStorage storage = new();

        string path = Path.GetTempFileName();

        try
        {
            SensorDevice sensor = new(
                "S001", "Temperature Sensor", "192.0.2.10",
                "°C", DeviceStatus.Online);

            storage.Save(path, new List<Device> { sensor });

            List<Device> devices = storage.Load(path);

            SensorDevice restored =
                Assert.IsType<SensorDevice>(Assert.Single(devices));

            Assert.Equal("S001", restored.Id);
            Assert.Equal("°C", restored.MeasurementUnit);
            Assert.Equal(DeviceStatus.Online, restored.Status);
        }
        finally
        {
            File.Delete(path);
        }
    }
    [Fact]
    public void Load_LegacyDeviceJson_ReturnsDevice()
    {
        DeviceStorage storage = new();
        string path = Path.GetTempFileName();

        try
        {
            string json = """
        [
            {
                "Id": "D001",
                "Name": "Sensor A",
                "IpAddress": "192.0.2.10",
                "Status": 0
            }
        ]
        """;

            File.WriteAllText(path, json);

            List<Device> devices = storage.Load(path);

            Device device = Assert.Single(devices);

            Assert.IsType<Device>(device);
            Assert.Equal("D001", device.Id);
            Assert.Equal(DeviceStatus.Online, device.Status);
        }
        finally
        {
            File.Delete(path);
        }
    }
}