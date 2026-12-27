namespace IoTDeviceMonitor;

public class DeviceMonitorFacade
{
    private readonly DeviceManager manager;
    private readonly DeviceStorage storage;
    private readonly ActivityLogger logger;
    private readonly string dataPath;

    public DeviceMonitorFacade(
        DeviceManager manager,
        DeviceStorage storage,
        ActivityLogger logger,
        string dataPath)
    {
        this.manager = manager;
        this.storage = storage;
        this.logger = logger;
        this.dataPath = dataPath;
    }

    public bool AddDevice(Device device, out string? warning)
    {
        warning = null;

        if (!manager.AddDevice(device))
            return false;

        try
        {
            storage.Save(dataPath, manager.Devices.ToList());
        }
        catch
        {
            manager.RemoveDevice(device);
            throw;
        }

        try
        {
            logger.Log($"Device added: {device.Id}");
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException)
        {
            warning = $"Device saved, but logging failed: {ex.Message}";
        }

        return true;
    }
}