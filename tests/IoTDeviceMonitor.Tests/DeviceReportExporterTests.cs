using IoTDeviceMonitor;

namespace IoTDeviceMonitor.Tests;

public class DeviceReportExporterTests
{
    [Fact]
    public void Export_MixedStatuses_WritesCorrectCounts()
    {
        DeviceReportExporter exporter = new();
        string path = Path.GetTempFileName();

        try
        {
            List<Device> devices = new()
            {
                new("D001", "Sensor A", "192.0.2.10", DeviceStatus.Online),
                new("D002", "Sensor B", "192.0.2.11", DeviceStatus.Online),
                new("D003", "Sensor C", "192.0.2.12", DeviceStatus.Offline)
            };

            exporter.Export(path, devices);

            string[] lines = File.ReadAllLines(path);

            Assert.Equal(
                new[]
                {
                    "Status,Count",
                    "Online,2",
                    "Offline,1",
                    "Maintenance,0"
                },
                lines);
        }
        finally
        {
            File.Delete(path);
        }
    }
}