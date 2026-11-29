/*******************************************************************
 * Name: Michael Stoller
 * Date: 11/29/2026
 * Assignment: 3.8 Project
 *
 * Manages its collection of planned stops, and generates a trip
 * summary.
 *******************************************************************/

namespace StopPointLite.Models;

public sealed class RVTrip
{
    private readonly List<TripStop> stops = new();
    public int TripId { get; set; }
    public string Name { get; set; }
    public string StartLocation { get; set; }
    public string Destination { get; set; }
    public IReadOnlyList<TripStop> Stops => stops.AsReadOnly();

    public RVTrip(string name, string startLocation, string destination)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(startLocation)
            || string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Trip name, start, and destination are required.");
        Name = name.Trim();
        StartLocation = startLocation.Trim();
        Destination = destination.Trim();
    }

    public void AddStop(TripStop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        if (stop.TripId != TripId) throw new ArgumentException("Stop belongs to a different trip.");
        if (stops.Any(existing => existing.StopId == stop.StopId && stop.StopId != 0))
            throw new ArgumentException("Stop already belongs to the trip.");
        stops.Add(stop);
    }

    public bool RemoveStop(int stopId) => stops.RemoveAll(stop => stop.StopId == stopId) > 0;

    public IReadOnlyList<TripStop> GetStops() => stops
        .OrderBy(stop => stop.PlannedOrder).ThenBy(stop => stop.StopId).ToList();

    public string GetSummary()
    {
        var lines = new List<string>
        {
            $"Trip: {Name} (ID: {TripId})",
            $"From: {StartLocation}  To: {Destination}",
            $"Stops: {stops.Count}"
        };
        if (stops.Count == 0) lines.Add("No stops planned yet.");
        foreach (TripStop stop in GetStops()) lines.Add($"  ID {stop.StopId}: {stop.GetDisplayDetails()}");
        return string.Join(Environment.NewLine, lines);
    }
}
