using IoTDeviceMonitor;
using System.Text.Json;

DeviceManager manager = new();
DeviceStorage storage = new();

ActivityLogger logger = new(
    Path.Combine(Environment.CurrentDirectory, "activity-log.txt"));

string dataPath = Path.Combine(
    Environment.CurrentDirectory, "devices.json");

DeviceMonitorFacade facade = new(
    manager, storage, logger, dataPath);

try
{
    List<Device> savedDevices = storage.Load(dataPath);

    foreach (Device device in savedDevices)
    {
        if (!manager.AddDevice(device))
        {
            Console.WriteLine("Duplicate device found in JSON.");
            return;
        }
    }
}
catch (Exception ex) when (
    ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
{
    Console.WriteLine($"Could not load device data: {ex.Message}");
    return;
}

while (true)
{
    ConsoleDisplay.ShowDashboard(manager.Devices);

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Device ID: ");
            string id = Console.ReadLine() ?? string.Empty;

            Console.Write("Device name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("IP address: ");
            string ipAddress = Console.ReadLine() ?? string.Empty;

            try
            {
                Console.Write("Device type (1 = Standard, 2 = Sensor): ");
                string? deviceType = Console.ReadLine();

                Device device;

                if (deviceType == "2")
                {
                    Console.Write("Measurement unit (e.g. °C): ");
                    string unit = Console.ReadLine() ?? string.Empty;

                    device = new SensorDevice(id, name, ipAddress, unit);
                }
                else if (deviceType == "1")
                {
                    device = new Device(id, name, ipAddress);
                }
                else
                {
                    Console.WriteLine("Invalid device type.");
                    break;
                }

                bool added = facade.AddDevice(device, out string? warning);

                Console.WriteLine(added
                    ? "Device added successfully."
                    : "Device ID or IP address already exists.");

                if (warning is not null)
                {
                    Console.WriteLine(warning);
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException or IOException
                    or UnauthorizedAccessException or JsonException)
            {
                Console.WriteLine(
                    $"Could not complete the operation: {ex.Message}");
            }

            break;
        case "2":
            if (manager.Devices.Count == 0)
            {
                Console.WriteLine("No devices available.");
                break;
            }

            ConsoleDisplay.ShowDevices(manager.Devices);

            break;
        case "3":
            Console.Write("Enter device ID: ");
            string deviceId = Console.ReadLine() ?? string.Empty;

            Device? foundDevice = manager.Devices.FirstOrDefault(
                device => device.Id.Equals(
                    deviceId.Trim(), StringComparison.OrdinalIgnoreCase));

            if (foundDevice is null)
            {
                Console.WriteLine("Device not found.");
                break;
            }

            Console.WriteLine("1. Online");
            Console.WriteLine("2. Offline");
            Console.WriteLine("3. Maintenance");
            Console.Write("Choose status: ");

            DeviceStatus? status = Console.ReadLine() switch
            {
                "1" => DeviceStatus.Online,
                "2" => DeviceStatus.Offline,
                "3" => DeviceStatus.Maintenance,
                _ => null
            };

            if (status is null)
            {
                Console.WriteLine("Invalid status.");
                break;
            }

            try
            {
                facade.UpdateStatus(foundDevice, status.Value, out string? warning);

                Console.WriteLine("Status updated successfully.");

                if (warning is not null)
                    Console.WriteLine(warning);
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException or JsonException)
            {
                Console.WriteLine($"Could not save status: {ex.Message}");
            }

            break;
        case "4":
            Console.Write("Enter device ID or name: ");
            string query = Console.ReadLine() ?? string.Empty;

            List<Device> results = manager.SearchDevices(query);

            if (results.Count == 0)
            {
                Console.WriteLine("No matching devices found.");
                break;
            }

            ConsoleDisplay.ShowDevices(results);

            break;
        case "5":
            Console.WriteLine("1. Sort by name");
            Console.WriteLine("2. Sort by ID");
            Console.Write("Choose sorting method: ");

            IDeviceSorter? sorter = Console.ReadLine() switch
            {
                "1" => new NameDeviceSorter(),
                "2" => new IdDeviceSorter(),
                _ => null
            };

            if (sorter is null)
            {
                Console.WriteLine("Invalid sorting method.");
                break;
            }

            List<Device> sortedDevices = manager.SortDevices(sorter);

            if (sortedDevices.Count == 0)
            {
                Console.WriteLine("No devices available.");
                break;
            }

            ConsoleDisplay.ShowDevices(sortedDevices);

            break;
        case "6":
            if (manager.Devices.Count == 0)
            {
                Console.WriteLine("No devices available.");
                break;
            }

            string reportPath = Path.Combine(
                Environment.CurrentDirectory,
                $"device-health-{Guid.NewGuid():N}.csv");

            DeviceReportExporter exporter = new();

            try
            {
                exporter.Export(reportPath, manager.Devices.ToList());

                Console.WriteLine("Report exported successfully.");
                Console.WriteLine($"File location: {reportPath}");
            }
            catch (Exception ex) when (
                ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Export failed: {ex.Message}");
            }

            break;
        case "0":
            return;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}
