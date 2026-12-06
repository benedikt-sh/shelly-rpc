using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Status of the WiFi connection, as returned by WiFi.GetStatus.
///
///		Official API Documentation: https://shelly-api-docs.shelly.cloud/gen2/ComponentsAndServices/WiFi#status
/// </summary>
public class WiFiStatus
{
	/// <summary>
	///		IP address of the device in the network, <c>null</c> if disconnected.
	/// </summary>
	[JsonPropertyName("sta_ip")]
	public string? StationIp { get; set; }

	/// <summary>
	///		Not part of the documented response.
	/// </summary>
	[JsonPropertyName("sta_ip6")]
	public string[]? StationIp6 { get; set; }

	/// <summary>
	///		Status of the connection: <c>disconnected</c>, <c>connecting</c>, <c>connected</c> or <c>got ip</c>.
	/// </summary>
	[JsonPropertyName("status")]
	public string Status { get; set; } = string.Empty;

	/// <summary>
	///		SSID of the network, <c>null</c> if disconnected.
	/// </summary>
	[JsonPropertyName("ssid")]
	public string? Ssid { get; set; }

	/// <summary>
	///		BSSID of the access point. Only reported while connected.
	/// </summary>
	[JsonPropertyName("bssid")]
	public string? Bssid { get; set; }

	/// <summary>
	///		Channel of the network. Only reported while connected.
	/// </summary>
	[JsonPropertyName("channel")]
	public int? Channel { get; set; }

	/// <summary>
	///		Strength of the signal in dBm.
	/// </summary>
	[JsonPropertyName("rssi")]
	public double Rssi { get; set; }

	/// <summary>
	///		Number of clients connected to the access point of the device. Only reported if the access point and
	///		the range extender are enabled.
	/// </summary>
	[JsonPropertyName("ap_client_count")]
	public int? AccessPointClientCount { get; set; }
}
