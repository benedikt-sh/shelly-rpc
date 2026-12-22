using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Devices managed by the Shelly cloud, as returned by BLE.CloudRelay.List.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blecloudrelaylist
/// </summary>
public class BleCloudRelayList
{
	/// <summary>
	///		Revision number of the list.
	/// </summary>
	[JsonPropertyName("rev")]
	public int Revision { get; set; }

	/// <summary>
	///		MAC addresses of the devices.
	/// </summary>
	[JsonPropertyName("addrs")]
	public string[] Addresses { get; set; } = [];
}
