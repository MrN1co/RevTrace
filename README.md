# RevTrace

RevTrace is a vehicle telemetry and trip-tracking application for cars and motorcycles. It combines a Blazor WebAssembly frontend with an ASP.NET Core API to manage vehicles, record trips, and review route and telemetry data.

## Features

- Manage a garage of cars, motorcycles, and trucks, including make, model, year, and vehicle name.
- Create, edit, and delete vehicles. Deleting a vehicle also deletes its trips and associated telemetry.
- Browse trip history, with trips grouped by vehicle as well as a complete trip list.
- Open trip details to review the route, duration, distance, speed, engine RPM, coolant temperature, and recorded telemetry samples.
- Edit trip title, start and end times, and distance, or delete a trip and its recorded data.
- View a dashboard with the active trip or the most recently recorded trip.
- Render route previews locally in the browser; route coordinates are not sent to an external map provider.

## Technology

- .NET 8
- Blazor WebAssembly
- ASP.NET Core Web API
- Entity Framework Core 8
- PostgreSQL with PostGIS for spatial route data
- NetTopologySuite for spatial data support

## Repository structure

| Project | Purpose |
| --- | --- |
| `RevTrace.Client` | Blazor WebAssembly user interface |
| `RevTrace.Api` | ASP.NET Core API, persistence, and database migrations |
| `RevTrace.Shared` | DTOs and shared types used by the client and API |

## Requirements

- .NET 8 SDK
- PostgreSQL with the PostGIS extension installed
- A PostgreSQL database for RevTrace

## Run locally

1. Create a PostgreSQL database named `revtracedb`. The API migrations configure the PostGIS extension and create the application tables.
2. Configure the API database connection string. For local development, use .NET user secrets rather than committing credentials:

   ```sh
   dotnet user-secrets init --project RevTrace.Api
   dotnet user-secrets set "ConnectionStrings:TraceContext" "YOUR_POSTGRES_CONNECTION_STRING" --project RevTrace.Api
   ```

   Replace `YOUR_POSTGRES_CONNECTION_STRING` with your PostgreSQL connection string.

3. From the repository root, start the API:

   ```sh
   dotnet run --project RevTrace.Api --launch-profile http
   ```

   The HTTP profile listens at `http://localhost:5148`. In Development, the API exposes Swagger UI at `http://localhost:5148/swagger`. On startup, the API applies pending Entity Framework migrations and inserts a small set of sample vehicles and a trip when the vehicle table is empty.

4. In another terminal, start the Blazor client:

   ```sh
   dotnet run --project RevTrace.Client --launch-profile http
   ```

   The HTTP profile serves the client at `http://localhost:5293`. The client API URL is configured in `RevTrace.Client/wwwroot/appsettings.json` under `ApiBaseUrl`.

The API's `Cors:AllowedOrigins` configuration must include the exact origin used by the browser to open the client. The default development configuration includes the HTTP and HTTPS client launch-profile origins. If you change the client address or port, update the API's allowed origins and restart the API.

For HTTPS development, run the API and client with their `https` launch profiles instead. The API HTTPS profile uses `https://localhost:7155`; update `ApiBaseUrl` to match and ensure the development HTTPS certificate is trusted.

## Build

Build the complete solution from the repository root:

```sh
dotnet build RevTrace.sln
```

Individual projects can also be built with:

```sh
dotnet build RevTrace.Client/RevTrace.Client.csproj
dotnet build RevTrace.Api/RevTrace.Api.csproj
```

## API overview

The API uses JSON request and response bodies. IDs in the routes are GUIDs.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/vehicles` | List vehicles |
| `GET` | `/vehicles/{id}` | Get vehicle details |
| `POST` | `/vehicles` | Create a vehicle |
| `PUT` | `/vehicles` | Update a vehicle |
| `DELETE` | `/vehicles/{id}` | Delete a vehicle and its trip history |
| `GET` | `/trips?page={page}&pageSize={pageSize}` | Get a page of trips |
| `GET` | `/trips/vehicle/{vehicleId}?page={page}&pageSize={pageSize}` | List completed trips for a vehicle |
| `GET` | `/trips/{id}` | Get trip details |
| `POST` | `/trips` | Create a trip |
| `PUT` | `/trips` | Update a trip |
| `DELETE` | `/trips/{id}` | Delete a trip and its telemetry |
| `GET` | `/dataframes/{id}` | Get telemetry samples for a trip |
| `GET` | `/dataframes/route/{id}` | Get route coordinates for a trip |
| `POST` | `/dataframes` | Add a batch of telemetry samples |
| `DELETE` | `/dataframes/{tripId}/{timeStamp}` | Delete a telemetry sample |
| `GET` | `/complete/{id}` | Complete a trip |

In the development environment, the API's Swagger UI provides interactive endpoint documentation.

## Configuration

The API reads its PostgreSQL connection from the `ConnectionStrings:TraceContext` configuration key. The corresponding environment variable name is `ConnectionStrings__TraceContext`.

Other relevant settings:

- `Cors:AllowedOrigins` in `RevTrace.Api/appsettings.json` controls which browser origins can call the API.
- `ApiBaseUrl` in `RevTrace.Client/wwwroot/appsettings.json` sets the API address used by the browser client.