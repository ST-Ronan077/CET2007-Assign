namespace IoTDeviceMonitor;

public static class ConsoleDisplay
{
    private const string Divider = "------------------------------------------------";

    public static void ShowDashboard(IReadOnlyList<Device> devices)
    {
        Console.WriteLine();
        WriteLine(Divider, ConsoleColor.DarkCyan);
        WriteLine("             IoT DEVICE MONITOR", ConsoleColor.Cyan);
        WriteLine("               Control Console", ConsoleColor.DarkCyan);
        WriteLine(Divider, ConsoleColor.DarkCyan);
        Console.WriteLine();
        WriteLine("DEVICE SUMMARY", ConsoleColor.Cyan);
        Console.WriteLine($"  Total        {devices.Count}");
        WriteLine($"  Online       {devices.Count(d => d.Status == DeviceStatus.Online)}", ConsoleColor.Green);
        WriteLine($"  Offline      {devices.Count(d => d.Status == DeviceStatus.Offline)}", ConsoleColor.Red);
        WriteLine($"  Maintenance  {devices.Count(d => d.Status == DeviceStatus.Maintenance)}", ConsoleColor.Yellow);
        Console.WriteLine();
        WriteLine("MAIN MENU", ConsoleColor.Cyan);
        Console.WriteLine("  [1] Add device");
        Console.WriteLine("  [2] View devices");
        Console.WriteLine("  [3] Update status");
        Console.WriteLine("  [4] Search devices");
        Console.WriteLine("  [5] Sort devices");
        Console.WriteLine("  [6] Export health report");
        Console.WriteLine("  [0] Exit");
        Console.WriteLine();
        Console.Write("Choose an option: ");
    }

    public static void ShowDevices(IEnumerable<Device> devices)
    {
        Console.WriteLine();
        WriteLine($"{"ID",-10} {"NAME",-20} {"IP ADDRESS",-39} STATUS", ConsoleColor.Cyan);
        WriteLine(Divider, ConsoleColor.DarkCyan);

        foreach (Device device in devices)

        {
            Console.Write($"{device.Id,-10} {device.Name,-20} {device.IpAddress,-39} ");
            ConsoleColor color = device.Status switch
            {
                DeviceStatus.Online => ConsoleColor.Green,
                DeviceStatus.Offline => ConsoleColor.Red,
                _ => ConsoleColor.Yellow
            };
            WriteLine(device.Status.ToString(), color);
            if (device is SensorDevice sensor)
            {
                Console.WriteLine($"  Measurement unit: {sensor.MeasurementUnit}");
            }
        }
    }

    private static void WriteLine(string text, ConsoleColor color)
    {
        if (Console.IsOutputRedirected)
        {
            Console.WriteLine(text);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }
}
