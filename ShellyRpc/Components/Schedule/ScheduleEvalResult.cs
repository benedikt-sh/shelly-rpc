using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Execution times of a cron expression, as returned by Schedule.Eval.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Schedule#scheduleeval
/// </summary>
public class ScheduleEvalResult
{
	/// <summary>
	///		Unix timestamp (UTC) used as current time.
	/// </summary>
	[JsonPropertyName("now")]
	public long Now { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the next execution, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("next")]
	public long? Next { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the previous execution, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("prev")]
	public long? Previous { get; set; }
}
