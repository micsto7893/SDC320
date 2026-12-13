/*******************************************************************
 * Name: Michael Stoller
 * Date: 12/6/2026
 * Assignment: 4.6 Project
 *
 * Implements parameterized SQLite CRUD operations and schema creation.
 *******************************************************************/

using Microsoft.Data.Sqlite;
using StopPointLite.Models;

namespace StopPointLite.Data;

// SQLite persistence for RV trips and their stops.
public sealed class TripRepository
{
    private readonly string connectionString;

    public TripRepository(string? databasePath = null)
    {
        // Store the local database next to the running application for this course project.
        string path = databasePath ?? Path.Combine(AppContext.BaseDirectory, "stoppoint_lite.db");
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true
        }.ToString();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }

    public void InitializeDatabase()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Trips (
                TripId INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                StartLocation TEXT NOT NULL,
                Destination TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Stops (
                StopId INTEGER PRIMARY KEY AUTOINCREMENT,
                TripId INTEGER NOT NULL,
                Name TEXT NOT NULL,
                Location TEXT NOT NULL,
                StopCategory TEXT NOT NULL CHECK (StopCategory IN ('Campground', 'Overnight')),
                PlannedOrder INTEGER NOT NULL CHECK (PlannedOrder > 0),
                EstimatedNightlyCost REAL NULL,
                Amenities TEXT NULL,
                Notes TEXT NULL,
                FOREIGN KEY (TripId) REFERENCES Trips(TripId) ON DELETE CASCADE
            );
            """;
        command.ExecuteNonQuery();
    }

    public void CreateTrip(RVTrip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Trips (Name, StartLocation, Destination)
            VALUES ($name, $start, $destination);
            SELECT last_insert_rowid();
            """;
        AddTripParameters(command, trip);
        trip.TripId = Convert.ToInt32(command.ExecuteScalar());
    }

    public List<RVTrip> GetTrips()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT TripId, Name, StartLocation, Destination FROM Trips ORDER BY TripId;";
        var trips = new List<RVTrip>();
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                trips.Add(new RVTrip(reader.GetString(1), reader.GetString(2), reader.GetString(3))
                { TripId = reader.GetInt32(0) });
        }
        // RVTrip owns its stop objects; hydrate the collection when loading a trip.
        foreach (var trip in trips)
            foreach (var stop in GetStops(trip.TripId))
                trip.AddStop(stop);
        return trips;
    }

    public bool UpdateTrip(RVTrip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Trips SET Name = $name, StartLocation = $start,
            Destination = $destination WHERE TripId = $id;
            """;
        AddTripParameters(command, trip);
        command.Parameters.AddWithValue("$id", trip.TripId);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteTrip(int tripId)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Trips WHERE TripId = $id;";
        command.Parameters.AddWithValue("$id", tripId);
        // Foreign key ON DELETE CASCADE removes its Stops records.
        return command.ExecuteNonQuery() > 0;
    }

    public void AddStop(TripStop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Stops
            (TripId, Name, Location, StopCategory, PlannedOrder, EstimatedNightlyCost, Amenities, Notes)
            VALUES ($trip, $name, $location, $category, $order, $cost, $amenities, $notes);
            SELECT last_insert_rowid();
            """;
        AddStopParameters(command, stop);
        stop.StopId = Convert.ToInt32(command.ExecuteScalar());
    }

    public List<TripStop> GetStops(int tripId)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT StopId, TripId, Name, Location, StopCategory, PlannedOrder,
                   EstimatedNightlyCost, Amenities, Notes
            FROM Stops WHERE TripId = $trip ORDER BY PlannedOrder, StopId;
            """;
        command.Parameters.AddWithValue("$trip", tripId);
        var stops = new List<TripStop>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            int parentId = reader.GetInt32(1);
            string name = reader.GetString(2);
            string location = reader.GetString(3);
            string category = reader.GetString(4);
            int order = reader.GetInt32(5);
            decimal? cost = reader.IsDBNull(6) ? null : Convert.ToDecimal(reader.GetDouble(6));
            string amenities = reader.IsDBNull(7) ? "" : reader.GetString(7);
            string notes = reader.IsDBNull(8) ? "" : reader.GetString(8);
            TripStop stop = category == "Campground"
                ? new CampgroundStop(parentId, name, location, order, cost, notes, amenities)
                : new OvernightStop(parentId, name, location, order, cost, notes);
            stop.StopId = id;
            stops.Add(stop);
        }
        return stops;
    }

    public bool UpdateStop(TripStop stop)
    {
        ArgumentNullException.ThrowIfNull(stop);
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Stops SET TripId = $trip, Name = $name, Location = $location,
            StopCategory = $category, PlannedOrder = $order, EstimatedNightlyCost = $cost,
            Amenities = $amenities, Notes = $notes WHERE StopId = $id;
            """;
        AddStopParameters(command, stop);
        command.Parameters.AddWithValue("$id", stop.StopId);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeleteStop(int stopId)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Stops WHERE StopId = $id;";
        command.Parameters.AddWithValue("$id", stopId);
        return command.ExecuteNonQuery() > 0;
    }

    private static void AddTripParameters(SqliteCommand command, RVTrip trip)
    {
        command.Parameters.AddWithValue("$name", trip.Name);
        command.Parameters.AddWithValue("$start", trip.StartLocation);
        command.Parameters.AddWithValue("$destination", trip.Destination);
    }

    private static void AddStopParameters(SqliteCommand command, TripStop stop)
    {
        command.Parameters.AddWithValue("$trip", stop.TripId);
        command.Parameters.AddWithValue("$name", stop.Name);
        command.Parameters.AddWithValue("$location", stop.Location);
        command.Parameters.AddWithValue("$category", stop is CampgroundStop ? "Campground" : "Overnight");
        command.Parameters.AddWithValue("$order", stop.PlannedOrder);
        // SQLite REAL stores the optional estimated amount; null remains SQL NULL.
        command.Parameters.AddWithValue("$cost", stop.EstimatedNightlyCost.HasValue
            ? (object)(double)stop.EstimatedNightlyCost.Value : DBNull.Value);
        command.Parameters.AddWithValue("$amenities", stop is CampgroundStop campground
            ? (object)campground.Amenities : DBNull.Value);
        command.Parameters.AddWithValue("$notes", stop.Notes);
    }
}
