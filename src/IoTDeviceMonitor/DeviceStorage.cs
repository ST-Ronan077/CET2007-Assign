using System.Text.Json;

namespace IoTDeviceMonitor;

public class DeviceStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    public void Save(string filePath, List<Device> devices)
    {
        string json = JsonSerializer.Serialize(devices, Options);
        File.WriteAllText(filePath, json);
    }

    public List<Device> Load(string filePath)
    {
        try
        {
            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<List<Device>>(json, Options)
                ?? throw new JsonException("Device data is empty.");
        }
        catch (FileNotFoundException)
        {
            return new List<Device>();
        }
        catch (DirectoryNotFoundException)
        {
            return new List<Device>();
        }
    }
}