using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		State of the provisioning of the device.
/// </summary>
public class SysProvisioning
{
	/// <summary>
	///		Provisioning stage: <c>pending</c> or <c>confirmed</c>.
	/// </summary>
	[JsonPropertyName("stage")]
	public string Stage { get; set; } = string.Empty;

	/// <summary>
	///		Unix timestamp (UTC) of the start of the stage.
	/// </summary>
	[JsonPropertyName("started_at")]
	public long StartedAt { get; set; }

	/// <summary>
	///		Uptime in seconds at the start of the stage.
	/// </summary>
	[JsonPropertyName("started_ut")]
	public long StartedAtUptime { get; set; }

	/// <summary>
	///		Duration of the stage in seconds.
	/// </summary>
	[JsonPropertyName("duration")]
	public int Duration { get; set; }
}
