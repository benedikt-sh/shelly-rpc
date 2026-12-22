using System.Text.Json.Serialization;

namespace ShellyRpc.Components.Ble;

/// <summary>
///		Data of the last advertisement received from a device managed by the Shelly cloud.
/// </summary>
public class BleCloudRelayInfo
{
	/// <summary>
	///		Name of the device. Only reported during active scans.
	/// </summary>
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	/// <summary>
	///		Model id of the device, <c>0</c> if unknown. Only reported during active scans.
	/// </summary>
	[JsonPropertyName("model")]
	public int Model { get; set; }

	/// <summary>
	///		Base64 encoded service data by the UUID of the service.
	/// </summary>
	[JsonPropertyName("sdata")]
	public Dictionary<string, string> ServiceData { get; set; } = new Dictionary<string, string>();

	/// <summary>
	///		Base64 encoded manufacturer data by the UUID of the manufacturer.
	/// </summary>
	[JsonPropertyName("mdata")]
	public Dictionary<string, string> ManufacturerData { get; set; } = new Dictionary<string, string>();

	/// <summary>
	///		Unix timestamp (UTC) of the advertisement.
	/// </summary>
	[JsonPropertyName("last_seen")]
	public long LastSeen { get; set; }
}
