/*******************************************************************
 * Name: Michael Stoller
 * Date: 12/6/2026
 * Assignment: 4.6 Project
 *
 * Inherits from TripStop and represents overnight parking locations 
 * with their own formatted display information.
 *******************************************************************/

namespace StopPointLite.Models;

public sealed class OvernightStop : TripStop
{
    public OvernightStop(int tripId, string name, string location, int plannedOrder,
        decimal? estimatedNightlyCost = null, string notes = "")
        : base(tripId, name, location, plannedOrder, estimatedNightlyCost, notes) { }

    public override string GetDisplayDetails() => $"[Overnight Parking] {CommonDetails()}";
}
