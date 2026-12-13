# StopPoint Lite (beta)

A C#/.NET 8 console application for organizing RV trips and campground or overnight-parking stops using a local SQLite database. This is a small, offline-oriented companion concept inspired by the larger StopPoint trip-planning website.

## Features

- Create, view, edit, and delete trips with a starting location and destination.
- Add, view, edit, and delete campground and overnight-parking stops.
- Store stop order, optional estimated nightly cost, amenities, and notes.
- View an ordered trip summary.
- Save records locally with SQLite across application restarts.

## Run locally

Install the .NET 8 SDK and open the folder containing `StopPointLite.csproj`. Then run:

```bash
dotnet restore
dotnet build
dotnet run
```

Initial package restoration requires an internet connection. Once the dependencies are installed, the application runs without a network connection. The database `stoppoint_lite.db` is created in the application output folder.

## Architecture

- `Program.cs` — starts the application.
- `UI/ConsoleMenu.cs` — text menus, user input, and feedback.
- `Interfaces/IStopDisplay.cs` — stop display contract.
- `Models/TripStop.cs` — abstract base class.
- `Models/CampgroundStop.cs` and `Models/OvernightStop.cs` — specialized stop types.
- `Models/RVTrip.cs` — trip information and collection of ordered stops.
- `Data/TripRepository.cs` — SQLite schema and parameterized CRUD operations.

## Data model

SQLite has `Trips` and `Stops` tables, linked by `Stops.TripId`. A trip can have many stops; deleting a trip cascades to its stops. Stop categories are stored to reconstruct the correct C# type.

## Scope

StopPoint Lite does not yet include maps, routing, website synchronization, or a mobile interface. Nightly prices are manually entered estimates, not live quotes.

## Project Summary

StopPoint Lite was developed as an object-oriented C# course project to create an offline-friendly RV trip and stop manager. The solution uses an interface, abstract base class, inheritance, polymorphism, composition, constructors, access modifiers, and a separate SQLite repository. A major implementation challenge was moving from in-memory Week 3 data to persistent Week 4 storage and ensuring saved stops reappear correctly in the trip summary. Keeping the application focused on core planning and CRUD functionality allowed the design to remain manageable and provides a foundation for a possible future offline mobile companion.
