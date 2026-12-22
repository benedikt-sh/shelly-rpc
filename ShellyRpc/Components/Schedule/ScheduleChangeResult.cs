using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Result of a change of the schedule jobs, as returned by Schedule.Update, Schedule.Delete and Schedule.DeleteAll.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduleupdate
/// </summary>
public class ScheduleChangeResult
{
	/// <summary>
	///		Revision number of the schedules after the change.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
