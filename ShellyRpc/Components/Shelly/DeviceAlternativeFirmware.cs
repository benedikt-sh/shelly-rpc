using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Alternative firmware variant of the device.
/// </summary>
public class DeviceAlternativeFirmware
{
	/// <summary>
	///		Display name of the firmware.
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	///		Description of the firmware.
	/// </summary>
	[JsonPropertyName("desc")]
	public string Description { get; set; } = string.Empty;

	/// <summary>
	///		Available stable version, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("stable")]
	public DeviceFirmwareUpdate? Stable { get; set; }

	/// <summary>
	///		Available beta version, <c>null</c> if there is none.
	/// </summary>
	[JsonPropertyName("beta")]
	public DeviceFirmwareUpdate? Beta { get; set; }
}
