/*******************************************************************
 * Name: Michael Stoller
 * Date: 11/29/2026
 * Assignment: 3.8 Project
 *
 * Manages creating, retrieving, updating, and deleting trips and
 * stops.
 *******************************************************************/
using StopPointLite.Models;

namespace StopPointLite.Data;

public sealed class TripRepository
{
    private readonly List<RVTrip> trips = new();
    private int nextTripId = 1;
    private int nextStopId = 1;

    public TripRepository() { }

    public void InitializeDatabase()
    {
        // Week 4 TODO: create SQLite Trips/Stops tables and enable foreign keys.
    }

    public void CreateTrip(RVTrip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        trip.TripId = nextTripId++;
        trips.Add(trip);
    }

    public List<RVTrip> GetTrips() => trips.ToList();

    public bool UpdateTrip(RVTrip trip) => trips.Any(t => t.TripId == trip.TripId);

    public bool DeleteTrip(int tripId) => trips.RemoveAll(t => t.TripId == tripId) > 0;

    public void AddStop(TripStop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        RVTrip trip = GetTripOrThrow(stop.TripId);
        stop.StopId = nextStopId++;
        trip.AddStop(stop);
    }

    public List<TripStop> GetStops(int tripId) => GetTripOrThrow(tripId).GetStops().ToList();

    public bool UpdateStop(TripStop stop)
    {
        RVTrip trip = GetTripOrThrow(stop.TripId);
        TripStop? existing = trip.Stops.FirstOrDefault(s => s.StopId == stop.StopId);
        if (existing is null) return false;
        // Also supports a change of category, which changes the C# subtype.
        trip.RemoveStop(existing.StopId);
        trip.AddStop(stop);
        return true;
    }

    public bool DeleteStop(int stopId)
    {
        foreach (RVTrip trip in trips)
            if (trip.RemoveStop(stopId)) return true;
        return false;
    }

    private RVTrip GetTripOrThrow(int tripId) =>
        trips.FirstOrDefault(t => t.TripId == tripId)
        ?? throw new ArgumentException("Trip not found.");
}
