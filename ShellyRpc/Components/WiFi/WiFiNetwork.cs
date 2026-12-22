using System.Text.Json.Serialization;

namespace ShellyRpc.Components.WiFi;

/// <summary>
///		Network found by a scan.
/// </summary>
public class WiFiNetwork
{
	/// <summary>
	///		SSID of the network, <c>null</c> if it is hidden.
	/// </summary>
	[JsonPropertyName("ssid")]
	public string? Ssid { get; set; }

	/// <summary>
	///		BSSID of the network.
	/// </summary>
	[JsonPropertyName("bssid")]
	public string Bssid { get; set; } = string.Empty;

	/// <summary>
	///		Authentication method: <c>0</c> open, <c>1</c> WEP, <c>2</c> WPA PSK, <c>3</c> WPA2 PSK, <c>4</c> WPA/WPA2
	///		PSK or <c>5</c> WPA2 Enterprise.
	/// </summary>
	[JsonPropertyName("auth")]
	public int Authentication { get; set; }

	/// <summary>
	///		Channel of the network.
	/// </summary>
	[JsonPropertyName("channel")]
	public int Channel { get; set; }

	/// <summary>
	///		Strength of the signal in dBm.
	/// </summary>
	[JsonPropertyName("rssi")]
	public double Rssi { get; set; }
}
