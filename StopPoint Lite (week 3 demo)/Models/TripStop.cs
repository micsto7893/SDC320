/*******************************************************************
 * Name: Michael Stoller
 * Date: 11/29/2026
 * Assignment: 3.8 Project
 *
 * Stores common trip stop information.
 *******************************************************************/

using StopPointLite.Interfaces;

namespace StopPointLite.Models;

// Common properties and behavior for all stops on a trip.
public abstract class TripStop : IStopDisplay
{
    public int StopId { get; set; }
    public int TripId { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public int PlannedOrder { get; set; }
    public decimal? EstimatedNightlyCost { get; set; }
    public string Notes { get; set; }

    protected TripStop(int tripId, string name, string location, int plannedOrder,
        decimal? estimatedNightlyCost = null, string notes = "")
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Stop name and location are required.");
        if (plannedOrder < 1) throw new ArgumentOutOfRangeException(nameof(plannedOrder));
        if (estimatedNightlyCost < 0) throw new ArgumentOutOfRangeException(nameof(estimatedNightlyCost));

        TripId = tripId;
        Name = name.Trim();
        Location = location.Trim();
        PlannedOrder = plannedOrder;
        EstimatedNightlyCost = estimatedNightlyCost;
        Notes = notes.Trim();
    }

    public abstract string GetDisplayDetails();

    protected string CommonDetails()
    {
        string cost = EstimatedNightlyCost.HasValue
            ? $" | Estimated cost: {EstimatedNightlyCost.Value:C}"
            : "";
        string notes = string.IsNullOrWhiteSpace(Notes) ? "" : $" | Notes: {Notes}";
        return $"{PlannedOrder}. {Name} ({Location}){cost}{notes}";
    }

    public override string ToString() => GetDisplayDetails();
}
