using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Schedule job of the device.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#schedule-object-structure
/// </summary>
public class ScheduleJob
{
	/// <summary>
	///		Id of the schedule job.
	/// </summary>
	[JsonPropertyName("id")]
	public int Id { get; set; }

	/// <summary>
	///		<c>true</c> if the schedule job is enabled, <c>false</c> otherwise.
	/// </summary>
	[JsonPropertyName("enable")]
	public bool Enabled { get; set; }

	/// <summary>
	///		Cron expression that defines when the schedule job is executed.
	/// </summary>
	[JsonPropertyName("timespec")]
	public string Timespec { get; set; } = string.Empty;

	/// <summary>
	///		Methods called by the schedule job.
	/// </summary>
	[JsonPropertyName("calls")]
	public ScheduleCall[] Calls { get; set; } = [];
}
