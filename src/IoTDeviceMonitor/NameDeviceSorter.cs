namespace IoTDeviceMonitor;

public class NameDeviceSorter : IDeviceSorter
{
    public List<Device> Sort(List<Device> devices)
    {
        List<Device> sorted = new(devices);

        for (int i = 0; i < sorted.Count - 1; i++)
        {
            int smallest = i;

            for (int j = i + 1; j < sorted.Count; j++)
            {
                if (string.Compare(
                    sorted[j].Name,
                    sorted[smallest].Name,
                    StringComparison.OrdinalIgnoreCase) < 0)
                {
                    smallest = j;
                }
            }

            (sorted[i], sorted[smallest]) =
                (sorted[smallest], sorted[i]);
        }

        return sorted;
    }
}