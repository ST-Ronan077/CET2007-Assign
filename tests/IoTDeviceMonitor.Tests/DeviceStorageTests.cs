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
}