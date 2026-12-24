using System.Text;

namespace IoTDeviceMonitor;

public class DeviceReportExporter
{
    public void Export(string filePath, List<Device> devices)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(devices);

        StringBuilder report = new();
        report.AppendLine("Status,Count");

        foreach (DeviceStatus status in Enum.GetValues<DeviceStatus>())
        {
            int count = devices.Count(device => device.Status == status);
            report.AppendLine($"{status},{count}");
        }

        File.WriteAllText(filePath, report.ToString());
    }
}