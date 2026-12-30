# Add Device - Sequence Diagram

```mermaid
sequenceDiagram
    actor User
    participant P as Program
    participant F as DeviceMonitorFacade
    participant M as DeviceManager
    participant S as DeviceStorage
    participant L as ActivityLogger

   User->>P: Enter device details and select type
P->>P: Create and validate Device or SensorDevice
    P->>F: AddDevice(device, out warning)
    F->>M: AddDevice(device)
    M-->>F: Added or duplicate

    alt Duplicate device
        F-->>P: false
        P-->>User: Device already exists
    else Device added
        F->>S: Save(device list)
        alt Save fails
            S-->>F: Exception
            F->>M: RemoveDevice(device)
            F-->>P: Rethrow exception
            P-->>User: Show error
        else Save succeeds
            S-->>F: Saved
            F->>L: Log(device added)
            alt Logging fails
                L-->>F: Exception
                F-->>P: true with warning
                P-->>User: Show success and warning
            else Logging succeeds
                L-->>F: Logged
                F-->>P: true
                P-->>User: Device added successfully
            end
        end
    end
```