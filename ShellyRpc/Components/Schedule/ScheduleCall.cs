using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Schedule;

/// <summary>
///		Method called by a schedule job.
/// </summary>
public class ScheduleCall
{
	/// <summary>
	///		Name of the RPC method, for example <c>Switch.Set</c>.
	/// </summary>
	[JsonPropertyName("method")]
	public string Method { get; set; } = string.Empty;

	/// <summary>
	///		Parameters of the method, <c>null</c> if there are none.
	/// </summary>
	[JsonPropertyName("params")]
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public JsonObject? Parameters { get; set; }
}
