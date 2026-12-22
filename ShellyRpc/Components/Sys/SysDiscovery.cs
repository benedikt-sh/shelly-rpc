using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		State of a running scan for other Shelly devices.
/// </summary>
public class SysDiscovery
{
	/// <summary>
	///		Unix timestamp (UTC) of the start of the scan.
	/// </summary>
	[JsonPropertyName("started_at")]
	public long StartedAt { get; set; }

	/// <summary>
	///		Duration of the scan in seconds.
	/// </summary>
	[JsonPropertyName("duration")]
	public int Duration { get; set; }
}
