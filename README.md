# CampusCompass 2.0 — NMU Indoor Navigation

CampusCompass 2.0 is an indoor-navigation project intended to help students, staff and visitors find destinations inside campus buildings. It combines a mobile application with a backend service and structured navigation data to support indoor route planning.

> **Project status:** Prototype / academic portfolio project. Do not describe it as a university-wide production deployment unless that has been completed and verified.

## The problem

Outdoor navigation tools are useful for getting to a campus, but they may not provide enough detail once someone enters a large building. Visitors can struggle to locate rooms, offices, lecture venues or other destinations, particularly when they are unfamiliar with the building.

CampusCompass 2.0 explores how mapped indoor spaces and route calculation can make it easier to find a destination inside a building.

## Project goals

- Provide a mobile interface for indoor wayfinding.
- Organise navigation information by building and floor.
- Represent walkable routes using connected navigation nodes.
- Calculate a route between a selected starting point and destination.
- Display the resulting route on an indoor floor map.
- Support ways of identifying a starting location, including manual selection and QR-based location selection where configured.

## Features

The project work includes the following capabilities:

- **Mobile navigation interface** built with Flutter.
- **Building and floor selection** for navigating mapped indoor environments.
- **Destination selection** to choose where the user wants to go.
- **Node-and-connection route model** to represent paths through an indoor space.
- **Shortest-path routing** to calculate a path through connected navigation points.
- **Floor-plan visualisation** to show the route to the user.
- **Starting-location selection**, including manual selection and QR-based workflows where configured.
- **Backend integration** to provide and manage navigation information.

The exact buildings, floors, destinations and QR codes available depend on the navigation data configured in the project.

## Technology

The repository is organised into two main areas:

| Area | Technology |
|---|---|
| Mobile application | Flutter / Dart |
| Backend | ASP.NET Core |
| Data storage | SQL Server |

The mobile client communicates with the backend to retrieve or work with navigation information. The backend supports the application's data and API layer.

## High-level architecture

```text
Flutter mobile application
          |
          | HTTP / API requests
          v
ASP.NET Core backend
          |
          v
Navigation data and persistence
          |
          v
SQL Server
```

## How route planning works

The indoor environment can be represented as a graph:

- **Nodes** represent navigation points, such as corridor intersections or other mapped positions.
- **Connections (edges)** represent walkable links between nodes.
- **Weights** can represent distance or another route cost.
- A shortest-path algorithm finds a low-cost route from the selected start node to the destination node.

The mobile application then visualises the resulting route in the context of the relevant floor plan.

## Repository structure

The GitHub repository currently contains these main folders:

```text
CampusCompass2.0/
├── backend/
├── mobile/
├── .gitattributes
├── .gitignore
└── mobile.zip
```

- `backend/` — backend service source.
- `mobile/` — Flutter mobile application source.
- `mobile.zip` — an archived copy of the mobile project.

## Getting started

### Prerequisites

Install:

- [Flutter SDK](https://docs.flutter.dev/get-started/install)
- [Dart SDK](https://dart.dev/get-dart) (normally included with Flutter)
- [Android Studio](https://developer.android.com/studio) or another supported Flutter IDE
- [Android SDK](https://developer.android.com/studio)
- [.NET SDK](https://dotnet.microsoft.com/download)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server)
- [Git](https://git-scm.com/)

### 1. Clone the repository

```bash
git clone https://github.com/hlumisaxakaxa17-bit/CampusCompass2.0.git
cd CampusCompass2.0
```

### 2. Set up the backend

Open the `backend/` directory and locate the solution (`.sln`) or project (`.csproj`) file.

From the directory containing the backend project file:

```bash
dotnet restore
```

Configure the SQL Server connection string using the configuration keys expected by the backend. Keep local credentials and signing keys out of source control.

If the project uses Entity Framework Core migrations, apply them using the migration setup documented by the backend:

```bash
dotnet ef database update
```

Start the backend from the directory containing its API project:

```bash
dotnet run
```

Record the local API address printed by the application. The mobile app must be configured to use an API address reachable from the device or emulator.

### 3. Set up the Flutter application

Open a second terminal:

```bash
cd mobile
flutter pub get
```

Check that Flutter recognises your device or emulator:

```bash
flutter devices
```

Run the application:

```bash
flutter run
```

### 4. Configure the API address

Before testing the mobile application, check the API base URL in the mobile source and configure it for your environment.

Important:
- An Android emulator generally cannot reach the host computer through `localhost`; use the emulator's host-machine address where appropriate.
- A physical Android device must be able to reach the development computer over the network.
- Ensure the backend is listening on an address accessible to the device and that firewall rules allow the connection.

The exact configuration file and API URL depend on the current source code.

## Testing and demonstration

A useful demonstration should show:

1. Opening the mobile application.
2. Selecting a building and floor with available map data.
3. Selecting a destination.
4. Selecting or identifying a starting location.
5. Generating a route.
6. Viewing the route on the floor-plan display.

Only demonstrate QR-based navigation for locations where the corresponding QR codes and navigation records have been configured.

## What this project demonstrates

CampusCompass 2.0 demonstrates practical experience with:

- Cross-platform mobile development using Flutter.
- Backend and mobile application integration.
- REST API communication.
- Relational data and navigation modelling.
- Graph-based route planning and shortest-path concepts.
- Translating floor-plan information into a navigable representation.
- Debugging issues across multiple application layers.

## Future improvements

Potential next steps include:

- Expanding and validating building and floor coverage.
- Improving map calibration and route alignment.
- Adding accessibility-aware route preferences.
- Providing clearer instructions when a destination or route is unavailable.
- Adding automated tests for route calculation and API integration.
- Improving setup documentation and providing a short demonstration video.

## Repository

[View CampusCompass 2.0 on GitHub](https://github.com/hlumisaxakaxa17-bit/CampusCompass2.0)

---

*This README describes the project at a high level. Keep setup commands, supported features, route algorithm details and configuration instructions aligned with the current implementation.*
