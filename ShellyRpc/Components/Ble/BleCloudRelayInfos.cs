using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Data received from the devices managed by the Shelly cloud, as returned by BLE.CloudRelay.ListInfos.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/BLE#blecloudrelaylistinfos
/// </summary>
public class BleCloudRelayInfos
{
	/// <summary>
	///		Unix timestamp (UTC) of the response.
	/// </summary>
	[JsonPropertyName("ts")]
	public long Timestamp { get; set; }

	/// <summary>
	///		Index of the first device in the response.
	/// </summary>
	[JsonPropertyName("offset")]
	public int Offset { get; set; }

	/// <summary>
	///		Number of devices in the response.
	/// </summary>
	[JsonPropertyName("count")]
	public int Count { get; set; }

	/// <summary>
	///		Total number of devices.
	/// </summary>
	[JsonPropertyName("total")]
	public int Total { get; set; }

	/// <summary>
	///		Data of the devices by their MAC address.
	/// </summary>
	[JsonPropertyName("devices")]
	public Dictionary<string, BleCloudRelayInfo>[] Devices { get; set; } = [];
}
