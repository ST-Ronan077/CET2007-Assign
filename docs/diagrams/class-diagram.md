# IoT Device Monitor - Class Diagram

```mermaid
classDiagram
    class Device {
        +string Id
        +string Name
        +string IpAddress
        +DeviceStatus Status
        +UpdateStatus(DeviceStatus status) void
    }

    class SensorDevice {
        +string MeasurementUnit
    }

    class DeviceStatus {
        <<enumeration>>
        Online
        Offline
        Maintenance
    }

    class DeviceManager {
        -List~Device~ devices
        +AddDevice(Device device) bool
        +SearchDevices(string query) List~Device~
        +SortDevices(IDeviceSorter sorter) List~Device~
        -RemoveDevice(Device device) void
    }

    class IDeviceSorter {
        <<interface>>
        +Sort(List~Device~ devices) List~Device~
    }

    class NameDeviceSorter {
        +Sort(List~Device~ devices) List~Device~
    }

    class IdDeviceSorter {
        +Sort(List~Device~ devices) List~Device~
    }

    class DeviceMonitorFacade {
        -DeviceManager manager
        -DeviceStorage storage
        -ActivityLogger logger
        +AddDevice(Device device, out string warning) bool
        +UpdateStatus(Device device, DeviceStatus status, out string warning) void
    }

    class DeviceStorage {
        +Save(string filePath, List~Device~ devices) void
        +Load(string filePath) List~Device~
    }

    class ActivityLogger {
        -string filePath
        +Log(string message) void
    }

    class DeviceReportExporter {
        +Export(string filePath, List~Device~ devices) void
    }

    DeviceManager "1" o-- "0..*" Device : manages
    Device --> DeviceStatus : has status

    IDeviceSorter <|.. NameDeviceSorter
    IDeviceSorter <|.. IdDeviceSorter
    DeviceManager ..> IDeviceSorter : uses

    DeviceMonitorFacade --> DeviceManager
    DeviceMonitorFacade --> DeviceStorage
    DeviceMonitorFacade --> ActivityLogger

    DeviceStorage ..> Device : serializes
    DeviceReportExporter ..> Device : summarises
        Device <|-- SensorDevice
```