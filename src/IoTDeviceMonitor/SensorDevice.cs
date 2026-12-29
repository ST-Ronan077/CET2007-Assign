using System;
using System.Collections.Generic;
using System.Text;

namespace IoTDeviceMonitor
{
    public class SensorDevice : Device
    {
        public string MeasurementUnit { get; }
        public SensorDevice(
    string id,
    string name,
    string ipAddress,
    string measurementUnit,
    DeviceStatus status = DeviceStatus.Offline)
    : base(id, name, ipAddress, status)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(measurementUnit);
            MeasurementUnit = measurementUnit.Trim();
        }
    }
}
