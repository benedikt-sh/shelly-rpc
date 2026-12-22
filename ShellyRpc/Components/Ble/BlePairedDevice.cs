using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Device paired with the Shelly device, as returned by BLE.ListPairedDevices.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blelistpaireddevices
/// </summary>
public class BlePairedDevice
{
	/// <summary>
	///		MAC address of the paired device.
	/// </summary>
	[JsonPropertyName("addr")]
	public string Address { get; set; } = string.Empty;

	/// <summary>
	///		Unix timestamp (UTC) of the pairing.
	/// </summary>
	[JsonPropertyName("ctime")]
	public long CreatedAt { get; set; }

	/// <summary>
	///		Unix timestamp (UTC) of the last connection.
	/// </summary>
	[JsonPropertyName("atime")]
	public long LastAccessedAt { get; set; }
}
