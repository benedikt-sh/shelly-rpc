using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Available firmware version.
/// </summary>
public class DeviceFirmwareUpdate
{
	/// <summary>
	///		Version of the firmware.
	/// </summary>
	[JsonPropertyName("version")]
	public string Version { get; set; } = string.Empty;

	/// <summary>
	///		Id of the build.
	/// </summary>
	[JsonPropertyName("build_id")]
	public string BuildId { get; set; } = string.Empty;
}
