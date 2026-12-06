/*******************************************************************
 * Name: Michael Stoller
 * Date: 12/6/2026
 * Assignment: 4.6 Project
 *
 * Inherits from TripStop and represents campground locations, 
 * including amenities and campground-specific display information.
 *******************************************************************/

namespace StopPointLite.Models;

public sealed class CampgroundStop : TripStop
{
    public string Amenities { get; set; }

    public CampgroundStop(int tripId, string name, string location, int plannedOrder,
        decimal? estimatedNightlyCost = null, string notes = "", string amenities = "")
        : base(tripId, name, location, plannedOrder, estimatedNightlyCost, notes)
    {
        Amenities = amenities.Trim();
    }

    public override string GetDisplayDetails()
    {
        string amenities = string.IsNullOrWhiteSpace(Amenities) ? "" : $" | Amenities: {Amenities}";
        return $"[Campground] {CommonDetails()}{amenities}";
    }
}
