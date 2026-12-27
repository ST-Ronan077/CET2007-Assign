namespace IoTDeviceMonitor;

public class IdDeviceSorter : IDeviceSorter
{
    public List<Device> Sort(List<Device> devices)
    {
        List<Device> sorted = new(devices);

        sorted.Sort((first, second) =>
            string.Compare(
                first.Id,
                second.Id,
                StringComparison.OrdinalIgnoreCase));

        return sorted;
    }
}