using IoTDeviceMonitor;
using System.Text.Json;

namespace IoTDeviceMonitor.Tests;

public class SensorDeviceTests
{
    [Fact]
    public void Constructor_ValidUnit_StoresTrimmedUnit()
    {
        SensorDevice sensor = new(
            "S001", "Temperature Sensor", "192.0.2.10", " °C ");

        Assert.Equal("°C", sensor.MeasurementUnit);
    }

    [Fact]
    public void Constructor_EmptyUnit_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new SensorDevice(
                "S002", "Humidity Sensor", "192.0.2.11", " "));
    }
    [Fact]
    public void SensorDevice_JsonRoundTrip_PreservesMeasurementUnit()
    {
        SensorDevice sensor = new(
            "S001", "Temperature Sensor", "192.0.2.10", "°C");

        List<Device> devices = new() { sensor };

        string json = JsonSerializer.Serialize(devices);

        List<Device> restored =
            JsonSerializer.Deserialize<List<Device>>(json)!;

        SensorDevice result = Assert.IsType<SensorDevice>(restored[0]);

        Assert.Equal("°C", result.MeasurementUnit);
    }
}