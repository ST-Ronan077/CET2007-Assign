using IoTDeviceMonitor;

List<Device> devices = new()
{
    new Device("D001", "Sensor A", "192.168.1.10", DeviceStatus.Online),
    new Device("D002", "Sensor B", "192.168.1.11", DeviceStatus.Offline),
    new Device("D003", "Sensor C", "192.168.1.12", DeviceStatus.Maintenance)
};

string reportPath = Path.Combine(
    Environment.CurrentDirectory,
    $"device-health-{Guid.NewGuid():N}.csv");

DeviceReportExporter exporter = new();
exporter.Export(reportPath, devices);

Console.WriteLine("CSV report created successfully.");
Console.WriteLine($"File location: {reportPath}");