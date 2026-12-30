# IoT Device Monitor

A C# console application for managing IoT device records.

## Features

- Add devices with unique IDs and IP addresses
- Update device status
- View and search devices
- Sort devices by name or ID
- Save and load JSON data
- Record activity in TXT logs
- Export health summaries as CSV
- Run automated unit tests
- Users can add sensors with measurement units.
- Sensor details are saved in JSON and displayed when viewing devices.

## Requirements

- .NET 10 SDK
- Git
- Visual Studio for IDE development

## Run locally

From the solution folder, run

```powershell
dotnet restore IoTDeviceMonitor.sln
dotnet build IoTDeviceMonitor.sln
dotnet run --project src/IoTDeviceMonitor
```

## Run tests

```powershell
dotnet test IoTDeviceMonitor.sln
```

## Project structure

- `src/IoTDeviceMonitor/` — Console application
- `tests/IoTDeviceMonitor.Tests/` — xUnit tests
- `docs/diagrams/` — UML diagrams
- `.github/workflows/` — GitHub Actions workflow
- `sample-devices.json` — Example device data

## Design patterns

### Strategy

The sorting strategies allow the application to switch between sorting by name and sorting by ID.

### Facade

`DeviceMonitorFacade` coordinates device management, JSON storage and activity logging.

## UML diagrams

- [Class diagram](docs/diagrams/class-diagram.md)
- [Sequence diagram](docs/diagrams/sequence-diagram.md)

## Continuous integration

GitHub Actions restores dependencies, builds the solution and runs the unit tests on pushes and pull requests to `main`.

## Data files

The application uses:

- `devices.json` for saved device records
- `activity-log.txt` for activity logs
- CSV files for exported health summaries

Generated local files are excluded from Git.