/*******************************************************************
 * Name: Michael Stoller
 * Date: 12/6/2026
 * Assignment: 4.6 Project
 *
 * Handles terminal menus, validation, and user interaction.
 *******************************************************************/

using StopPointLite.Data;
using StopPointLite.Models;

namespace StopPointLite.UI;

/// <summary>Terminal menus, input checking, and user feedback.</summary>
public sealed class ConsoleMenu
{
    private readonly TripRepository repository;

    public ConsoleMenu(TripRepository repository)
    {
        this.repository = repository;
    }

    public void Run()
    {
        repository.InitializeDatabase();
        while (true)
        {
            ShowMainMenu();
            switch (ReadMenuChoice(1, 5))
            {
                case 1: CreateTrip(); break;
                case 2: SelectTrip(); break;
                case 3: EditTrip(); break;
                case 4: DeleteTrip(); break;
                case 5: Console.WriteLine("Goodbye!"); return;
            }
        }
    }

    public void ShowMainMenu()
    {
        Console.WriteLine("\n=== StopPoint Lite ===");
        Console.WriteLine("Trips and stops are saved in local SQLite storage.");
        Console.WriteLine("1. Create Trip");
        Console.WriteLine("2. View / Select Trip");
        Console.WriteLine("3. Edit Trip");
        Console.WriteLine("4. Delete Trip");
        Console.WriteLine("5. Exit");
    }

    private void CreateTrip()
    {
        var trip = new RVTrip(ReadNonEmptyText("Trip name"),
            ReadNonEmptyText("Starting location"), ReadNonEmptyText("Destination"));
        repository.CreateTrip(trip);
        Console.WriteLine($"Created trip #{trip.TripId}: {trip.Name}");
    }

    private RVTrip? ChooseTrip()
    {
        var trips = repository.GetTrips();
        if (trips.Count == 0) { Console.WriteLine("No trips yet. Create one first."); return null; }
        foreach (var trip in trips)
            Console.WriteLine($"{trip.TripId}. {trip.Name} ({trip.StartLocation} -> {trip.Destination})");
        int id = ReadPositiveInt("Enter trip ID");
        RVTrip? selected = trips.FirstOrDefault(t => t.TripId == id);
        if (selected is null) Console.WriteLine("Trip ID not found.");
        return selected;
    }

    private void SelectTrip()
    {
        RVTrip? trip = ChooseTrip();
        if (trip is not null) ManageTrip(trip);
    }

    private void EditTrip()
    {
        RVTrip? trip = ChooseTrip();
        if (trip is null) return;
        trip.Name = ReadOptionalText($"Trip name [{trip.Name}]") is string name && name.Length > 0 ? name : trip.Name;
        trip.StartLocation = ReadOptionalText($"Start [{trip.StartLocation}]") is string start && start.Length > 0 ? start : trip.StartLocation;
        trip.Destination = ReadOptionalText($"Destination [{trip.Destination}]") is string end && end.Length > 0 ? end : trip.Destination;
        repository.UpdateTrip(trip);
        Console.WriteLine("Trip updated.");
    }

    private void DeleteTrip()
    {
        RVTrip? trip = ChooseTrip();
        if (trip is null) return;
        Console.Write($"Delete '{trip.Name}' and all of its stops? (y/N): ");
        if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
            Console.WriteLine(repository.DeleteTrip(trip.TripId) ? "Trip deleted." : "Trip not found.");
        else Console.WriteLine("Canceled.");
    }

    public void ManageTrip(RVTrip trip)
    {
        while (true)
        {
            Console.WriteLine($"\n=== {trip.Name} ===");
            Console.WriteLine("1. Add Stop\n2. View Stops\n3. Edit Stop\n4. Delete Stop\n5. Trip Summary\n6. Back");
            switch (ReadMenuChoice(1, 6))
            {
                case 1: AddStop(trip); break;
                case 2: ShowStops(trip); break;
                case 3: EditStop(trip); break;
                case 4: DeleteStop(trip); break;
                case 5: ShowTripSummary(trip); break;
                case 6: return;
            }
        }
    }

    private void ShowTripSummary(RVTrip trip)
    {
        // Reload from SQLite so changes made in this session are reflected in the summary.
        var refreshed = new RVTrip(trip.Name, trip.StartLocation, trip.Destination)
        { TripId = trip.TripId };
        foreach (var stop in repository.GetStops(trip.TripId))
            refreshed.AddStop(stop);
        Console.WriteLine(refreshed.GetSummary());
    }

    private void ShowStops(RVTrip trip)
    {
        var stops = repository.GetStops(trip.TripId);
        if (stops.Count == 0) { Console.WriteLine("No stops yet."); return; }
        foreach (TripStop stop in stops) Console.WriteLine($"ID {stop.StopId}: {stop}");
    }

    private TripStop? ChooseStop(RVTrip trip)
    {
        if (repository.GetStops(trip.TripId).Count == 0)
        { Console.WriteLine("No stops yet."); return null; }
        ShowStops(trip);
        int id = ReadPositiveInt("Enter stop ID");
        TripStop? stop = repository.GetStops(trip.TripId).FirstOrDefault(s => s.StopId == id);
        if (stop is null) Console.WriteLine("Stop ID not found for this trip.");
        return stop;
    }

    private void AddStop(RVTrip trip)
    {
        int category = ReadCategory();
        string name = ReadNonEmptyText("Stop name");
        string location = ReadNonEmptyText("Location");
        int order = ReadPositiveInt("Planned order (1, 2, 3 ...)");
        decimal? cost = ReadOptionalCost("Estimated nightly cost (blank if unknown)");
        string notes = ReadOptionalText("Notes (optional)");
        string amenities = category == 1 ? ReadOptionalText("Amenities (optional)") : "";
        TripStop stop = MakeStop(category, trip.TripId, name, location, order, cost, notes, amenities);
        repository.AddStop(stop);
        Console.WriteLine($"Added stop #{stop.StopId}.");
    }

    private void EditStop(RVTrip trip)
    {
        TripStop? old = ChooseStop(trip);
        if (old is null) return;
        Console.WriteLine("Re-enter the stop details; blank optional fields can be left empty.");
        int category = ReadCategory();
        string name = ReadNonEmptyText("Stop name");
        string location = ReadNonEmptyText("Location");
        int order = ReadPositiveInt("Planned order");
        decimal? cost = ReadOptionalCost("Estimated nightly cost (blank if unknown)");
        string notes = ReadOptionalText("Notes (optional)");
        string amenities = category == 1 ? ReadOptionalText("Amenities (optional)") : "";
        TripStop replacement = MakeStop(category, trip.TripId, name, location, order, cost, notes, amenities);
        replacement.StopId = old.StopId;
        Console.WriteLine(repository.UpdateStop(replacement) ? "Stop updated." : "Stop not found.");
    }

    private void DeleteStop(RVTrip trip)
    {
        TripStop? stop = ChooseStop(trip);
        if (stop is null) return;
        Console.Write($"Delete '{stop.Name}'? (y/N): ");
        if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
            Console.WriteLine(repository.DeleteStop(stop.StopId) ? "Stop deleted." : "Stop not found.");
        else Console.WriteLine("Canceled.");
    }

    private static TripStop MakeStop(int category, int tripId, string name, string location,
        int order, decimal? cost, string notes, string amenities) =>
        category == 1
            ? new CampgroundStop(tripId, name, location, order, cost, notes, amenities)
            : new OvernightStop(tripId, name, location, order, cost, notes);

    private static int ReadCategory()
    {
        Console.WriteLine("1. Campground\n2. Overnight Parking");
        return ReadMenuChoice(1, 2);
    }

    public static string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? answer = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(answer)) return answer;
            Console.WriteLine("Please enter a value.");
        }
    }

    private static string ReadOptionalText(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static int ReadMenuChoice(int min, int max)
    {
        while (true)
        {
            Console.Write("Choice: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= min && choice <= max)
                return choice;
            Console.WriteLine($"Enter a number from {min} to {max}.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0) return value;
            Console.WriteLine("Enter a positive whole number.");
        }
    }

    private static decimal? ReadOptionalCost(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? entry = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(entry)) return null;
            if (decimal.TryParse(entry, out decimal cost) && cost >= 0) return cost;
            Console.WriteLine("Enter a nonnegative amount (example: 35.50), or leave blank.");
        }
    }
}
