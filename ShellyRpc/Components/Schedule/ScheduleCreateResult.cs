using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Result of the creation of a schedule job, as returned by Schedule.Create.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#schedulecreate
/// </summary>
public class ScheduleCreateResult
{
	/// <summary>
	///		Id of the created schedule job.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		Revision number of the schedules after the change.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }
}
