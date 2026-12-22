using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		State of the active pairing mode.
/// </summary>
public class BlePairing
{
	/// <summary>
	///		Unix timestamp (UTC) of the start of the pairing mode.
	/// </summary>
	[JsonPropertyName("started_at")]
	public long StartedAt { get; set; }

	/// <summary>
	///		Duration of the pairing mode in seconds.
	/// </summary>
	[JsonPropertyName("duration")]
	public int Duration { get; set; }
}
