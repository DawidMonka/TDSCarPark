# CarPark API

## How To Run Locally

### Prerequisites

- .NET 8 SDK installed

### Run the application

From the solution directory run:

```bash
dotnet build
dotnet run --project CarParkApi/CarParkApi.csproj
```

After startup, Swagger should be available at:

```text
http://localhost:5224/swagger
```

### Run tests

From the solution directory run:

```bash
dotnet test
```

## Configuration

The application uses values from `CarParkApi/appsettings.json` which can be modified for expected Car Park setup:

- available parking spaces per vehicle type,
- rate per vehicle type/space,
- additional charge configuration

Because the database is in-memory, data is recreated on each application start.

## Assumptions

- Car park offers 3 types of parking spaces each dedicated to one of vehicle size
- It is not allowed for a vehicle to park on a space not applicable to it's vehicleType
- `vehicleType` is represented as an integer and matches the configured inventory in `appsettings.json`.
- Parking charges or invenotry can change over time so it is possible via `CarParkApi/appsettings.json`
- A vehicle cannot start a new parking session if a vehicle with the same registration number is already parked.
- If there is no available space for a given vehicle type, the API returns `404 Not Found`.
- The system state is not persisted between application restarts.

## Questions I Would Ask

- Should `VehicleCharge` be decimal not double?
- What is the exact expected pricing rule for the additional charge: per started interval, per full interval, or only for the remainder?

