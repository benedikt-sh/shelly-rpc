using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Schedule jobs of the device, as returned by Schedule.List.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#schedulelist
/// </summary>
public class ScheduleList
{
	/// <summary>
	///		Schedule jobs of the device.
	/// </summary>
	[JsonPropertyName("jobs")]
	public ScheduleJob[] Jobs { get; set; } = [];

	/// <summary>
	///		Revision number of the schedules.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
