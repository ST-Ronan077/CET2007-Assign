namespace IoTDeviceMonitor;

public interface IDeviceSorter
{
    List<Device> Sort(List<Device> devices);
}