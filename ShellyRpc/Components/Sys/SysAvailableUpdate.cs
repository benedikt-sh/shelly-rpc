using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Sys;

/// <summary>
///		Firmware update available for the device.
/// </summary>
public class SysAvailableUpdate
{
	/// <summary>
	///		Firmware version of the update.
	/// </summary>
	[JsonPropertyName("version")]
	public string Version { get; set; } = string.Empty;
}
