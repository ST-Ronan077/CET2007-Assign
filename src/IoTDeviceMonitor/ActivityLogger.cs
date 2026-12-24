namespace IoTDeviceMonitor;

public class ActivityLogger
{
    private readonly string filePath;

    public ActivityLogger(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        this.filePath = filePath;
    }

    public void Log(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        string entry = $"{DateTimeOffset.Now:O} - {message}";
        File.AppendAllText(filePath, entry + Environment.NewLine);
    }
}