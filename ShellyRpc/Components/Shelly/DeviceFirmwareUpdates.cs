using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Shelly;

/// <summary>
///		Available firmware updates, as returned by Shelly.CheckForUpdate.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/Shelly#shellycheckforupdate
/// </summary>
public class DeviceFirmwareUpdates
{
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

	/// <summary>
	///		Alternative firmware variants by their app name, for example with Zigbee instead of Matter. Empty if there
	///		are none.
	/// </summary>
	[JsonPropertyName("alt")]
	public Dictionary<string, DeviceAlternativeFirmware> Alternatives { get; set; } = new Dictionary<string, DeviceAlternativeFirmware>();
}
